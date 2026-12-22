using ClickHouse.Driver.ADO.Parameters;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using System;
using System.Collections.Generic;
using System.Data.Common;

namespace ClickHouse.EntityFrameworkCore.Storage.Internal;

public class ClickHouseRawSqlCommandBuilder : RawSqlCommandBuilder
{
    private readonly IRelationalCommandBuilderFactory _relationalCommandBuilderFactory;
    private readonly ClickHouseSqlGenerationHelper _sqlGenerationHelper;
    private readonly IParameterNameGeneratorFactory _parameterNameGeneratorFactory;
    private readonly IRelationalTypeMappingSource _typeMappingSource;
    
    public ClickHouseRawSqlCommandBuilder(
        IRelationalCommandBuilderFactory relationalCommandBuilderFactory,
        ISqlGenerationHelper sqlGenerationHelper,
        IParameterNameGeneratorFactory parameterNameGeneratorFactory,
        IRelationalTypeMappingSource typeMappingSource)
        : base(relationalCommandBuilderFactory, sqlGenerationHelper, parameterNameGeneratorFactory, typeMappingSource)
    {
        _relationalCommandBuilderFactory = relationalCommandBuilderFactory ?? throw new ArgumentNullException(nameof(relationalCommandBuilderFactory));
        _sqlGenerationHelper = (ClickHouseSqlGenerationHelper)sqlGenerationHelper ?? throw new ArgumentNullException(nameof(sqlGenerationHelper));
        _parameterNameGeneratorFactory = parameterNameGeneratorFactory ?? throw new ArgumentNullException(nameof(parameterNameGeneratorFactory));
        _typeMappingSource = typeMappingSource ?? throw new ArgumentNullException(nameof(typeMappingSource));
    }

    public override RawSqlCommand Build(string sql, IEnumerable<object?> parameters, IModel? model)
    {
        var relationalCommandBuilder = _relationalCommandBuilderFactory.Create();
        var substitutions = new List<string>();
        var parameterNameGenerator = _parameterNameGeneratorFactory.Create();
        var parameterValues = new Dictionary<string, object?>();

        foreach (var parameter in parameters)
        {
            if (parameter is DbParameter dbParameter)
            {
                var clickHouseDbParameter = (ClickHouseDbParameter)dbParameter;
                
                if (string.IsNullOrEmpty(dbParameter.ParameterName))
                {
                    dbParameter.ParameterName = _sqlGenerationHelper.GenerateParameterName(parameterNameGenerator.GenerateNext());
                }

                substitutions.Add(_sqlGenerationHelper.GenerateParameterName(dbParameter.ParameterName, clickHouseDbParameter.ClickHouseType));
                relationalCommandBuilder.AddRawParameter(dbParameter.ParameterName, dbParameter);
            }
            else
            {
                var typeMapping = parameter is null
                    ? model == null
                        ? _typeMappingSource.GetMappingForValue(null)
                        : _typeMappingSource.GetMappingForValue(null, model)
                    : model == null
                        ? _typeMappingSource.GetMapping(parameter.GetType())
                        : _typeMappingSource.GetMapping(parameter.GetType(), model);

                var clickHouseType = typeMapping.StoreType;

                var parameterName = parameterNameGenerator.GenerateNext();
                var substitutedName = _sqlGenerationHelper.GenerateParameterName(parameterName, clickHouseType);

                substitutions.Add(substitutedName);
                var nullable = parameter is null || parameter.GetType().IsNullableType();

                relationalCommandBuilder.AddParameter(parameterName, substitutedName, typeMapping, nullable);
                parameterValues.Add(parameterName, parameter);
            }
        }

        // ReSharper disable once CoVariantArrayConversion
        sql = string.Format(sql, substitutions.ToArray());

        return new RawSqlCommand(
            relationalCommandBuilder.Append(sql).Build(),
            parameterValues);
    }
}
