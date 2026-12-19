using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace ClickHouse.EntityFrameworkCore.Query.Expressions.Internal;

public class ClickHouseUnnestExpression : TableValuedFunctionExpression
{
    public const string OrdinalityColumnName = "_ordinal";

    public ClickHouseUnnestExpression(
        string alias,
        SqlExpression array,
        string columnName,
        bool withOrdinality = false,
        IReadOnlyDictionary<string, IAnnotation>? annotations = null)
        : base(alias, "arrayJoin", null, true, [array], annotations)
    {
        ColumnName = columnName;
        WithOrdinality = withOrdinality;
    }

    public virtual SqlExpression Array => (SqlExpression)Arguments[0];
    public virtual string ColumnName { get; }
    public virtual bool WithOrdinality { get; }

    protected override Expression VisitChildren(ExpressionVisitor visitor)
        => Update((SqlExpression)visitor.Visit(Array));

    public virtual ClickHouseUnnestExpression Update(SqlExpression array)
        => array == Array ? this : new(Alias, array, ColumnName, WithOrdinality, Annotations);

#if NET11_0_OR_GREATER
    public override TableValuedFunctionExpression Update(IReadOnlyList<Expression> arguments)
        => arguments is [SqlExpression array]
#else
    public override TableValuedFunctionExpression Update(IReadOnlyList<SqlExpression> arguments)
        => arguments is [var array]
#endif
            ? Update(array)
            : throw new ArgumentException("arrayJoin requires exactly one argument.", nameof(arguments));

    public override TableExpressionBase Clone(string? alias, ExpressionVisitor cloningExpressionVisitor)
        => new ClickHouseUnnestExpression(alias ?? Alias, (SqlExpression)cloningExpressionVisitor.Visit(Array), ColumnName, WithOrdinality, Annotations);

    public override TableValuedFunctionExpression WithAlias(string newAlias)
        => new ClickHouseUnnestExpression(newAlias, Array, ColumnName, WithOrdinality, Annotations);

    protected override TableValuedFunctionExpression WithAnnotations(IReadOnlyDictionary<string, IAnnotation> annotations)
        => new ClickHouseUnnestExpression(Alias, Array, ColumnName, WithOrdinality, annotations);

    public override Expression Quote()
        => New(
            typeof(ClickHouseUnnestExpression).GetConstructor(
                [typeof(string), typeof(SqlExpression), typeof(string), typeof(bool), typeof(IReadOnlyDictionary<string, IAnnotation>)])!,
            Constant(Alias),
            Array.Quote(),
            Constant(ColumnName),
            Constant(WithOrdinality),
            RelationalExpressionQuotingUtilities.QuoteAnnotations(Annotations));

    protected override void Print(ExpressionPrinter expressionPrinter)
    {
        if (WithOrdinality)
        {
            expressionPrinter.Append("(SELECT tupleElement(__array_entry, 1) AS ").Append(ColumnName)
                .Append(", toInt32(tupleElement(__array_entry, 2)) AS ").Append(OrdinalityColumnName)
                .Append(" FROM (SELECT arrayJoin(arrayZip(");
            expressionPrinter.Visit(Array);
            expressionPrinter.Append(", arrayEnumerate(");
            expressionPrinter.Visit(Array);
            expressionPrinter.Append("))) AS __array_entry)) AS ").Append(Alias);
        }
        else
        {
            expressionPrinter.Append("(SELECT arrayJoin(");
            expressionPrinter.Visit(Array);
            expressionPrinter.Append(") AS ").Append(ColumnName).Append(") AS ").Append(Alias);
        }
    }

    public override bool Equals(object? obj)
        => obj is ClickHouseUnnestExpression other
            && base.Equals(other)
            && ColumnName == other.ColumnName
            && WithOrdinality == other.WithOrdinality;

    public override int GetHashCode()
        => HashCode.Combine(base.GetHashCode(), ColumnName, WithOrdinality);
}
