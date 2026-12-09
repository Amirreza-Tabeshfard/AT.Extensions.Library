namespace AT.Extensions.XML.XUnit.Tests.OrderManagement;

public sealed class OrderExportWorkflowTests
{
    private readonly OrderExportService _sut = new();

    [Fact]
    public void Save_AmendedOrder_WritesXmlThatCanBeLoadedAgain()
    {
        var document = new FileInfo(SampleXmlFileProvider.GetPath("Orders", "valid-order.xml")).LoadFromFile();
        var destinationPath = Path.Combine(Path.GetTempPath(), $"AT.Extensions.XML.OrderExport.{Guid.NewGuid():N}.xml");

        try
        {
            var saved = _sut.Save(document, destinationPath);

            Assert.True(saved);
            Assert.True(File.Exists(destinationPath));

            var reloaded = new FileInfo(destinationPath).LoadFromFile();
            Assert.Equal("ORD-2026-001", reloaded.Root!.Attribute("orderId")?.Value);
            Assert.Equal("Mina Farhadi", reloaded.Descendants("FullName").Single().Value);
        }
        finally
        {
            if (File.Exists(destinationPath))
                File.Delete(destinationPath);
        }
    }
}