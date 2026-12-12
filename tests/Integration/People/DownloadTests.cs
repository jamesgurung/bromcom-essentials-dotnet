namespace BromcomEssentials.Tests.Integration.People;

[Trait("Category", "Integration")]
[Trait("Feature", "People")]
[Trait("Infrastructure", "InProcess")]
public class DownloadTests
{
  [Fact]
  public async Task GetPhotoIdsAsync_IncompleteRows_ReturnsOnlyUsableIdentifiers()
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { personID = 31, photo = "a+b/=" }, new { photo = "orphan" },
      new { personID = 32 }, new { personID = 33, photo = " " }));

    var photo = Assert.Single(await api.School.GetPhotoIdsAsync(TestContext.Current.CancellationToken));

    Assert.Equal(31, photo.PersonId);
    Assert.Equal("a+b/=", photo.PhotoId);
    Assert.Equal("/v2/PersonPhotos", Assert.Single(api.Requests).Path);
  }

  [Fact]
  public async Task GetPhotoAsync_ReservedCharactersInId_DownloadsOriginalBytesFromImageService()
  {
    byte[] bytes = [0, 255, 128, 1];
    using var api = new TestApi(_ => new HttpResponseMessage { Content = new ByteArrayContent(bytes) });

    var photo = await api.School.GetPhotoAsync("a+b/c= &?", TestContext.Current.CancellationToken);

    Assert.Equal(bytes, photo);
    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Get, request.Method);
    Assert.Equal("https", request.Uri.Scheme);
    Assert.Equal("cloudmis.bromcom.com", request.Uri.Host);
    Assert.Equal("/Nucleus/Framework/Components/Controls/ImageDisplay.ashx", request.Path);
    Assert.Equal("?EncID=a%2Bb%2Fc%3D%20%26%3F", request.Uri.Query);
  }

  [Theory]
  [InlineData(false, "{page:0}")]
  [InlineData(true, "createdDate>='2024-02-29T00:00:00' and (studentID=7 or studentID=9){page:0}")]
  public async Task GetStudentDocumentsAsync_OptionalFilters_RequestsAndMapsOrderedMetadata(bool filtered, string expectedFilter)
  {
    using var api = new TestApi(_ => TestApi.Rows(
      new { studentID = 9, objectID = 10, createdDate = "2024-02-29T00:00:00" },
      new { studentID = 7, objectID = 19, createdDate = "2024-03-01T00:00:00" },
      new { studentID = 7, objectID = 12, createdDate = "2024-02-29T00:00:00" },
      new { studentID = 7, objectID = 11, createdDate = "2024-02-29T00:00:00", ownerID = 39,
        documentName = " Plan ", documentType = " Letter ", fileName = " plan.pdf " }));

    var docs = await api.School.GetStudentDocumentsAsync(filtered ? new DateOnly(2024, 2, 29) : null,
      filtered ? [7, 9, 7] : null, TestContext.Current.CancellationToken);

    var request = Assert.Single(api.Requests);
    Assert.Equal("/v2/StudentDocumentObjects", request.Path);
    Assert.Equal(expectedFilter, request.EntityFilter);
    Assert.Equal([11, 12, 19, 10], docs.Select(x => x.Id));
    var first = docs[0];
    Assert.Equal(7, first.StudentId);
    Assert.Equal(39, first.OwnerId);
    Assert.Equal("Plan", first.Name);
    Assert.Equal("Letter", first.Type);
    Assert.Equal("plan.pdf", first.FileName);
    Assert.Equal(new DateTime(2024, 2, 29, 0, 0, 0, DateTimeKind.Utc), first.CreatedDate);
  }

  [Theory]
  [InlineData("", "")]
  [InlineData("AP+A", "00FF80")]
  public async Task GetStudentDocumentContentAsync_ValidBase64_ReturnsDecodedBytes(string encoded, string expectedHex)
  {
    using var api = new TestApi(_ => TestApi.Json($$$"""{"success":true,"data":{"content":"{{{encoded}}}"}}"""));

    var bytes = await api.School.GetStudentDocumentContentAsync(42, TestContext.Current.CancellationToken);

    Assert.Equal(Convert.FromHexString(expectedHex), bytes);
    var request = Assert.Single(api.Requests);
    Assert.Equal(HttpMethod.Get, request.Method);
    Assert.Equal("/v2/StudentDocumentObject", request.Path);
    Assert.Equal("42", request.Query("objectId"));
    Assert.Equal("173", request.Query("schoolId"));
  }
}
