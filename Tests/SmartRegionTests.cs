using Xunit;

namespace SmartRegionDemo.Tests
{
    public class SmartRegionTests
    {
        [Fact]
        public void Buffer_Allocated_And_Disposed()
        {
            using var region = SmartRegionManager.CreateRegion("TestRegion");
            var bufferOwner = region.AllocateBuffer<byte>(128);

            Assert.NotNull(bufferOwner);
            Assert.True(bufferOwner.Memory.Length >= 128);
            Assert.Equal(1, region.AllocatedBuffersCount);

            region.Dispose();

            // After dispose, buffer list should be empty
            Assert.Equal(0, region.AllocatedBuffersCount);
        }

        [Fact]
        public void Objects_Are_Tracked_And_Released()
        {
            var region = SmartRegionManager.CreateRegion("TestObjects");
            var processor = region.Create<JsonProcessor>();

            Assert.NotNull(processor);
            Assert.Equal(1, region.AllocatedObjectsCount);

            region.Dispose();

            Assert.Equal(0, region.AllocatedObjectsCount);
        }

        [Fact]
        public void JsonProcessor_Parses_OrderId_From_Sample()
        {
            using var region = SmartRegionManager.CreateRegion("JsonParsing");

            var bufferOwner = region.AllocateBuffer<byte>(4096);
            var buffer = bufferOwner.Memory;

            var jsonData = File.ReadAllBytes("sample.json");
            jsonData.CopyTo(buffer.Span);

            var processor = region.Create<JsonProcessor>();
            var orderId = processor.ParseDocument(buffer.Span);

            Assert.Equal("ORD-12345", orderId);
        }

        [Fact]
        public void Dispose_Twice_Does_Not_Throw()
        {
            var region = SmartRegionManager.CreateRegion("DoubleDispose");

            var bufferOwner = region.AllocateBuffer<byte>(64);
            var obj = region.Create<JsonProcessor>();

            region.Dispose();

            // Second dispose should be safe and idempotent
            var ex = Record.Exception(() => region.Dispose());
            Assert.Null(ex);
        }

        [Fact]
        public void Using_Disposed_Region_Throws()
        {
            var region = SmartRegionManager.CreateRegion("DisposedUse");
            region.Dispose();

            Assert.Throws<ObjectDisposedException>(() => region.Create<JsonProcessor>());
            Assert.Throws<ObjectDisposedException>(() => region.AllocateBuffer<byte>(32));
        }
    }
}
