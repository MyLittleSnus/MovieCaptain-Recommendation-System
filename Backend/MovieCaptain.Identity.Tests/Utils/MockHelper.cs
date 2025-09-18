using Microsoft.EntityFrameworkCore;
using Moq;

namespace MovieCaptain.Identity.Tests.Utils;

public static class MockHelper
{

	public static Mock<DbSet<T>> CreateDbSetMock<T>(IEnumerable<T> data) where T : class
	{
		IQueryable<T> queryableData = data.AsQueryable();

		Mock<DbSet<T>> dbSetMock = new Mock<DbSet<T>>();
		dbSetMock.As<IQueryable<T>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<T>(queryableData.Provider));
		dbSetMock.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryableData.Expression);
		dbSetMock.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryableData.ElementType);
		dbSetMock.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryableData.GetEnumerator());

		dbSetMock.As<IAsyncEnumerable<T>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
			.Returns(new TestAsyncEnumerator<T>(queryableData.GetEnumerator()));

		return dbSetMock;
	}
}