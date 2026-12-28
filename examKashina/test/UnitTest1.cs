using Xunit;
using examKashina;

namespace examKashina.Tests
{
    public class DijkstraTests
    {
        [Fact]
        public void Test()
        {
            // arr
            double[,] a = new double[,]
            {
                // 0     1     2     3
                { 0.0,  1.0, 10.0, double.MaxValue },
                { 1.0,  0.0,  2.0, 3.0             },
                { 10.0, 2.0,  0.0, double.MaxValue },
                { double.MaxValue, 3.0, double.MaxValue, 0.0 }
            };

            // act
            double[] dist = DijkstraModule.Dijkstra(a, 0);

            // ass
            Assert.Equal(0.0, dist[0]);   
            Assert.Equal(1.0, dist[1]);  
            Assert.Equal(3.0, dist[2]);   
            Assert.Equal(4.0, dist[3]);   
        }
    }
}