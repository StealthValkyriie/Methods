using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods
{
    public class Clown
    {
        //fields
        private float _funLevel;
        private int _numBalloons;
        private string _clownName;
        private string _clownDescription;
        private bool _beenPied;

        //props
        public float FunLevel { get { return _funLevel; } }
        public bool BeenPied { get { return _beenPied; } }

        //ctors
        public Clown(string name, string description)
        {
            _clownName = name;
            _clownDescription = description;
            _funLevel = 0;
            _numBalloons = 0;
        }
        //methods
        public void Juggle()
        {
            Console.WriteLine("The clown is juggling!");
            //check number of items
            //start juggling
            //increase fun level
        }
        public void HonkNose()
        {
            Console.WriteLine("The clown honks their nose!");
            //activate nose honker
            //generate sound
            //increase fun level
        }
        public void InflateBalloon()
        {
            Console.WriteLine("The clown is inflating a balloon!");
            //check balloon supply
            //inflate balloon
            //tie balloon
            //increase balloon count
        }
        public void PerformMagicTrick()
        {
            Console.WriteLine("The clown is performing a magic trick!");
            //select trick
            //perform trick
            //increase fun level
        }
        public void RideUnicycle()
        {
            Console.WriteLine("The clown is riding a unicycle!");
            //mount unicycle
            //pedal forward
            //maintain balance
            //increase fun level
        }
        public void BePied()
        {
            _beenPied = true;
            Console.WriteLine("The clown has been pied!");
            //react to being pied
            //decrease fun level
        }
    }
}
