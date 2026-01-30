namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Submarine submarine = new Submarine();
            submarine.MoveForwards();
            submarine.FireTorpedo();
            submarine.ActivateSonar();
            submarine.Submerge();
            submarine.Surface();
        }
    }
}
