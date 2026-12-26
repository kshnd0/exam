namespace examKashina
{
    public class Edge
    {
        public int From { get; set; }
        public int To { get; set; }
        public double Length { get; set; }

        public Edge(int from, int to, double length)
        {
            From = from;
            To = to;
            Length = length;
        }
    }
}