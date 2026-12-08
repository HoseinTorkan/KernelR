using System.Linq.Expressions;

namespace KernelR.Domain.Specifications;

public abstract class Specification<T> : ISpecification<T>
{
    public abstract Expression<Func<T, bool>> ToExpression();

    public bool IsSatisfiedBy(T entity) => ToExpression().Compile()(entity);

    public Specification<T> And(Specification<T> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new AndSpecification(this, other);
    }

    public Specification<T> Or(Specification<T> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return new OrSpecification(this, other);
    }

    public Specification<T> Not() => new NotSpecification(this);

    public static Specification<T> All() => new AllSpecification();

    public static Specification<T> None() => new NoneSpecification();

    private sealed class AndSpecification(Specification<T> left, Specification<T> right) : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression()
        {
            Expression<Func<T, bool>> leftExpression = left.ToExpression();
            Expression<Func<T, bool>> rightExpression = right.ToExpression();

            ParameterExpression parameter = Expression.Parameter(typeof(T), "x");

            Expression leftBody = new ParameterReplacer(leftExpression.Parameters[0], parameter)
                .Visit(leftExpression.Body)!;

            Expression rightBody = new ParameterReplacer(rightExpression.Parameters[0], parameter)
                .Visit(rightExpression.Body)!;

            BinaryExpression body = Expression.AndAlso(leftBody, rightBody);

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }
    }

    private sealed class OrSpecification(Specification<T> left, Specification<T> right) : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression()
        {
            Expression<Func<T, bool>> leftExpression = left.ToExpression();
            Expression<Func<T, bool>> rightExpression = right.ToExpression();

            ParameterExpression parameter = Expression.Parameter(typeof(T), "x");

            Expression leftBody = new ParameterReplacer(leftExpression.Parameters[0], parameter)
                .Visit(leftExpression.Body)!;

            Expression rightBody = new ParameterReplacer(rightExpression.Parameters[0], parameter)
                .Visit(rightExpression.Body)!;

            BinaryExpression body = Expression.OrElse(leftBody, rightBody);

            return Expression.Lambda<Func<T, bool>>(body, parameter);
        }
    }

    private sealed class NotSpecification(Specification<T> specification) : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression()
        {
            Expression<Func<T, bool>> expression = specification.ToExpression();

            UnaryExpression body = Expression.Not(expression.Body);

            return Expression.Lambda<Func<T, bool>>(body, expression.Parameters[0]);
        }
    }

    private sealed class AllSpecification : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression() => entity => true;
    }

    private sealed class NoneSpecification : Specification<T>
    {
        public override Expression<Func<T, bool>> ToExpression() => entity => false;
    }

    private sealed class ParameterReplacer(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
            => node == from
                ? to
                : base.VisitParameter(node);
    }
}
