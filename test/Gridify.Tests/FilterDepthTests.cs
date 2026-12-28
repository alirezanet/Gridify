using System;
using System.Linq;
using Gridify.Syntax;
using Xunit;

namespace Gridify.Tests;

public class FilterDepthTests
{
   private const int MaxDepth = 128;

   [Theory]
   [InlineData(",")]
   [InlineData("|")]
   public void ApplyFiltering_RejectsExpressionsAboveDepthLimit(string separator)
   {
      var filter = string.Join(separator, Enumerable.Repeat("Id=1", MaxDepth + 1));
      var exception = Assert.Throws<GridifyFilteringException>(() => Rows().ApplyFiltering(filter));
      Assert.Contains("maximum expression depth", exception.Message);
   }

   [Fact]
   public void ApplyFiltering_AcceptsExpressionAtDepthLimit()
   {
      var filter = string.Join(",", Enumerable.Repeat("Id=1", MaxDepth));
      Assert.Single(Rows().ApplyFiltering(filter));
   }

   [Fact]
   public void IsValid_RejectsCombinedGroupAndConditionDepth()
   {
      var conditions = string.Join(",", Enumerable.Repeat("Id=1", MaxDepth));
      var query = new GridifyQuery { Filter = $"({conditions})" };
      Assert.False(query.IsValid<Row>(out var errors));
      Assert.Contains(errors, error => error.Contains("maximum expression depth", StringComparison.Ordinal));
   }

   [Theory]
   [InlineData(true)]
   [InlineData(false)]
   public void Parse_RejectsGroupingAboveDepthLimit(bool hasClosingParentheses)
   {
      var opening = new string('(', MaxDepth + 1);
      var filter = hasClosingParentheses ? opening + "Id=1" + new string(')', MaxDepth + 1) : opening;
      var exception = Assert.Throws<GridifyFilteringException>(() => SyntaxTree.Parse(filter));
      Assert.Contains("maximum expression depth", exception.Message);
   }

   [Fact]
   public void Parse_RejectsRepeatedComparisonOperatorsAboveDepthLimit()
   {
      var filter = "Id" + new string('=', MaxDepth + 1);
      var exception = Assert.Throws<GridifyFilteringException>(() => SyntaxTree.Parse(filter));
      Assert.Contains("maximum expression depth", exception.Message);
   }

   [Fact]
   public void ApplyFiltering_AcceptsWideBalancedExpression()
   {
      var filter = "Id=1";
      for (var level = 0; level < 8; level++)
         filter = $"({filter},{filter})";

      Assert.Single(Rows().ApplyFiltering(filter));
   }

   private static IQueryable<Row> Rows() => new[] { new Row(1), new Row(2) }.AsQueryable();

   private sealed record Row(int Id);
}
