using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Helpers;

public static class PaginationHelper
{
    public static async Task<PagedResult<T>> CreatePagedResultAsync<T>(
        IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var totalCount = await query.CountAsync(ct);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, totalCount, page, pageSize, totalPages);
    }

    public static async Task<PagedResult<TResult>> CreatePagedResultAsync<TSource, TResult>(
        IQueryable<TSource> query,
        int page,
        int pageSize,
        Func<TSource, TResult> mapper,
        CancellationToken ct)
    {
        if (page < 1)
            page = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var totalCount = await query.CountAsync(ct);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var mappedItems = items.Select(mapper).ToList();

        return new PagedResult<TResult>(mappedItems, totalCount, page, pageSize, totalPages);
    }

    public static IQueryable<T> ApplySorting<T>(
        IQueryable<T> query,
        string? sortBy,
        string? sortOrder)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return query;

        var propertyInfo = typeof(T).GetProperty(sortBy);
        if (propertyInfo == null)
            return query;

        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, propertyInfo);
        var lambda = Expression.Lambda(property, parameter);

        var methodName = sortOrder?.ToLower() == "desc" ? "OrderByDescending" : "OrderBy";
        var resultExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            [typeof(T), propertyInfo.PropertyType],
            query.Expression,
            Expression.Quote(lambda));

        return query.Provider.CreateQuery<T>(resultExpression);
    }
}
