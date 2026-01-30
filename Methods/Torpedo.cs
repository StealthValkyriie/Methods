using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods
{
    internal class Torpedo
    {
        //fields
        private float _damage;
        private float _speed;
        private float _range;
        private float _noiseLevel;
        private bool _isLaunched;
        //Submarine is now a new 'data type' in our game, just like int, float, string, bool etc
        private Submarine _target;

        //props

        //ctors

        //public methods
        public void Launch(Submarine target)
        {
            _isLaunched = true;
            _target = target;
            Console.WriteLine("Torpedo launched at target submarine!");
            //check target
            //activate guidance system
            //propel towards target
        }

        //private methods are things the class does itself, not messages it receives from other classes
        private void ScanForTarget()
        {
            //scan for target logic
        }
        private void Move()
        {
            //movement logic
        }
    }
}
