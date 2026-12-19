using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace ClickHouse.EntityFrameworkCore.Query.Expressions.Internal;

public class ClickHouseLambdaExpression : SqlExpression, IEquatable<ClickHouseLambdaExpression>
{
    public ClickHouseLambdaExpression(SqlExpression[] args, SqlExpression body)
        : base(body.Type, body.TypeMapping)
    {
        Args = args;
        Body = body;
    }

    public SqlExpression[] Args { get; }
    public SqlExpression Body { get; }

    public virtual ClickHouseLambdaExpression Update(SqlExpression[] args, SqlExpression body)
        => Args.SequenceEqual(args) && Body == body ? this : new(args, body);

    protected override Expression VisitChildren(ExpressionVisitor visitor)
    {
        var args = Args.Select(arg => (SqlExpression)visitor.Visit(arg)).ToArray();
        return Update(args, (SqlExpression)visitor.Visit(Body));
    }

    public override Expression Quote()
        => New(
            typeof(ClickHouseLambdaExpression).GetConstructor([typeof(SqlExpression[]), typeof(SqlExpression)])!,
            NewArrayInit(typeof(SqlExpression), Args.Select(arg => arg.Quote())),
            Body.Quote());

    protected override void Print(ExpressionPrinter expressionPrinter)
    {
        expressionPrinter.Append("(");
        for (var i = 0; i < Args.Length; i++)
        {
            if (i > 0)
            {
                expressionPrinter.Append(", ");
            }

            expressionPrinter.Visit(Args[i]);
        }

        expressionPrinter.Append(") -> ");
        expressionPrinter.Visit(Body);
    }

    public bool Equals(ClickHouseLambdaExpression? other)
        => other is not null && base.Equals(other) && Args.SequenceEqual(other.Args) && Body.Equals(other.Body);

    public override bool Equals(object? obj) => obj is ClickHouseLambdaExpression other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(base.GetHashCode());
        foreach (var arg in Args)
        {
            hash.Add(arg);
        }
        hash.Add(Body);
        return hash.ToHashCode();
    }
}

public class ClickHouseLambdaParameterExpression : SqlExpression, IEquatable<ClickHouseLambdaParameterExpression>
{
    public ClickHouseLambdaParameterExpression(string name, Type type, RelationalTypeMapping? typeMapping, bool nullable)
        : base(type, typeMapping)
    {
        Name = name;
        IsNullable = nullable;
    }

    public string Name { get; }
    public bool IsNullable { get; }

    protected override Expression VisitChildren(ExpressionVisitor visitor) => this;

    public override Expression Quote()
        => New(
            typeof(ClickHouseLambdaParameterExpression).GetConstructor(
                [typeof(string), typeof(Type), typeof(RelationalTypeMapping), typeof(bool)])!,
            Constant(Name), Constant(Type), RelationalExpressionQuotingUtilities.QuoteTypeMapping(TypeMapping), Constant(IsNullable));

    protected override void Print(ExpressionPrinter expressionPrinter) => expressionPrinter.Append(Name);

    public bool Equals(ClickHouseLambdaParameterExpression? other)
        => other is not null && base.Equals(other) && Name == other.Name && IsNullable == other.IsNullable;

    public override bool Equals(object? obj) => obj is ClickHouseLambdaParameterExpression other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Name, IsNullable);
}
