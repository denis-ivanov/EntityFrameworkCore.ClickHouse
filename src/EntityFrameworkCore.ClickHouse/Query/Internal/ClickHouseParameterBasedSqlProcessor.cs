using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.EntityFrameworkCore.Storage.Internal;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;

namespace ClickHouse.EntityFrameworkCore.Query.Internal;

public class ClickHouseParameterBasedSqlProcessor : RelationalParameterBasedSqlProcessor
{
    public ClickHouseParameterBasedSqlProcessor(
        RelationalParameterBasedSqlProcessorDependencies dependencies,
        RelationalParameterBasedSqlProcessorParameters parameters)
        : base(dependencies, parameters)
    {
    }

    protected override Expression ProcessSqlNullability(Expression queryExpression, ParametersCacheDecorator Decorator)
    {
        return new ClickHouseSqlNullabilityProcessor(Dependencies, Parameters).Process(queryExpression, Decorator);
    }

    protected override Expression ExpandFromSqlParameter(Expression queryExpression, ParametersCacheDecorator decorator)
        => new ClickHouseRelationalParameterProcessor(Dependencies, decorator).Expand(queryExpression, decorator);

    private sealed class ClickHouseRelationalParameterProcessor(
        RelationalParameterBasedSqlProcessorDependencies dependencies,
        ParametersCacheDecorator decorator) : RelationalParameterProcessor(dependencies)
    {
        private readonly Dictionary<FromSqlExpression, Expression> _visited = new(ReferenceEqualityComparer.Instance);

        protected override Expression VisitExtension(Expression expression)
        {
            if (expression is not FromSqlExpression fromSql)
            {
                return base.VisitExtension(expression);
            }

            if (_visited.TryGetValue(fromSql, out var cached))
            {
                return cached;
            }

            var original = fromSql.Arguments switch
            {
                QueryParameterExpression parameter => (object?[])decorator.GetAndDisableCaching()[parameter.Name]!,
                ConstantExpression { Value: object?[] values } => values,
                NewArrayExpression array => array.Expressions.Select(e => ((SqlConstantExpression)e).Value).ToArray(),
                _ => null
            };
            if (original is not null)
            {
                foreach (var value in original)
                {
                    if (value is DbParameter { ParameterName: { } name } parameter)
                    {
                        decorator.GetAndDisableCaching();
                        parameter.ParameterName = name.TrimStart('@');
                    }
                }
            }

            var expanded = (FromSqlExpression)base.VisitExtension(fromSql);
            if (original is null)
            {
                return _visited[fromSql] = expanded;
            }

            if (expanded.Arguments is ConstantExpression { Value: CompositeRelationalParameter composite })
            {
                var parameters = composite.RelationalParameters
                    .Select((parameter, i) => (IRelationalParameter)new PlaceholderParameter(
                        parameter, GetPlaceholder(parameter.InvariantName, original[i])))
                    .ToArray();
                expanded = expanded.Update(Expression.Constant(new CompositeRelationalParameter(composite.InvariantName, parameters)));
            }
            else if (expanded.Arguments is ConstantExpression { Value: object[] constants })
            {
                var parameters = (object[])constants.Clone();
                for (var i = 0; i < parameters.Length; i++)
                {
                    if (parameters[i] is RawRelationalParameter raw && original[i] is DbParameter dbParameter)
                    {
                        parameters[i] = new RawRelationalParameter(GetPlaceholder(raw.InvariantName, dbParameter), dbParameter);
                    }
                }

                expanded = expanded.Update(Expression.Constant(parameters, typeof(object[])));
            }

            return _visited[fromSql] = expanded;
        }

        private string GetPlaceholder(string name, object? value)
        {
            string type;
            if (value is DbParameter parameter)
            {
                if (parameter is not ClickHouseDbParameter clickHouseParameter)
                {
                    throw new InvalidOperationException("Raw SQL parameters must be ClickHouseDbParameter instances.");
                }

                type = clickHouseParameter.ClickHouseType;
                if (string.IsNullOrEmpty(type))
                {
                    if (parameter.Value is null or DBNull)
                    {
                        throw new InvalidOperationException($"ClickHouseType must be specified for null parameter '{name}'.");
                    }

                    type = dependencies.TypeMappingSource.GetMappingForValue(parameter.Value).StoreType;
                }
            }
            else
            {
                type = value is null or DBNull
                    ? "Nullable(Nothing)"
                    : dependencies.TypeMappingSource.GetMappingForValue(value).StoreType;
            }

            return ((ClickHouseSqlGenerationHelper)dependencies.SqlGenerationHelper).GenerateParameterName(name, type);
        }
    }

    private sealed class PlaceholderParameter(IRelationalParameter inner, string placeholder) : IRelationalParameter
    {
        // FromSql uses InvariantName for SQL substitution; binding remains delegated to the original parameter.
        public string InvariantName => placeholder;

        public void AddDbParameter(DbCommand command, object? value) => inner.AddDbParameter(command, value);

        public void AddDbParameter(DbCommand command, IReadOnlyDictionary<string, object?>? values)
            => inner.AddDbParameter(command, values);
    }
}
