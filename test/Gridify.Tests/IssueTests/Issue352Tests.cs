using System.Linq;
using Xunit;

namespace Gridify.Tests.IssueTests;

public class Issue352Tests
{
   private static readonly TestClass[] Items =
   [
      new() { Id = 1, Name = "a" },
      new() { Id = 2, Name = "b" },
      new() { Id = 3, Name = "c" }
   ];

   [Theory]
   [InlineData("id=1|id=2,name=b", new[] { 1, 2 })]
   [InlineData("id=2,name=b|id=1", new[] { 1, 2 })]
   [InlineData("id=1,name=a|id=2,name=b|id=3,name=x", new[] { 1, 2 })]
   [InlineData("id=3|id=1|id=2,name=b,id=2", new[] { 1, 2, 3 })]
   [InlineData("(id=1|id=2),name=b", new[] { 2 })]
   [InlineData("name=b,(id=1|id=2)|id=3", new[] { 2, 3 })]
   public void ApplyFiltering_AndOperator_TakesPrecedenceOverOrOperator(string filter, int[] expectedIds)
   {
      // Act
      var actualIds = Items.AsQueryable().ApplyFiltering(filter).Select(item => item.Id).ToArray();

      // Assert
      Assert.Equal(expectedIds, actualIds);
   }
}
