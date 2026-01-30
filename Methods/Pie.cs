using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods
{
    public class Pie
    {
        //fields
        private Clown _targetClown;
        private bool _isThrown;
        private Clown clown;

        //props
        //ctors
        //methods
        public void ThrowPie()
        {
            _isThrown = true;
            _targetClown = clown; //assign target clown here
            Console.WriteLine("The pie has been thrown!");
            //check target
            //throw pie
            //make mess
        }
    }
}
