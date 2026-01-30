namespace Methods
{
    public class Submarine //class = script, object = component
    {
        //fields (stats)
        private float _speed;
        private float _oxygenLevel;
        private int _numCrewMembers;
        private bool _isSubmerged;

        public float Speed { get { return _speed; } }

        public int NumCrewMembers { get { return _numCrewMembers; } set { _numCrewMembers = value; } }


        //properties (ways of making some fields accessible to other classes)

        //constructors (how we control how new objects of this class are made)

        //methods (what messages other classes can send this one)
        public void MoveForwards()
        {
            Console.WriteLine("The submarine is moving forwards.");
            //check fuel
            //reduce fuel
            //check path is clear
            //move
            //generate noise
        }
        public void FireTorpedo()
        {
            Console.WriteLine("The submarine is firing a torpedo.");
            //check we have torpedoes
            //launch torpedo
            //reduce torpedo count
            //generate noise
            //reload torpedo tube
        }
        public void ActivateSonar()
        {
            Console.WriteLine("The submarine is activating sonar.");
            //check sonar is functional
            //emit sonar ping
            //receive echoes
            //process data
            //display to crew
        }
        public void Submerge()
        {
            Console.WriteLine("The submarine is submerging.");
            //check depth
            //adjust buoyancy
            //descend
            //update status
        }
        public void Surface()
        {
            Console.WriteLine("The submarine is surfacing.");
            //check depth
            //adjust buoyancy
            //ascend
            //update status
        }
    }
}
