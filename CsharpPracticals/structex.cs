using System;
using System.Collections.Generic;
using System.Text;

namespace CsharpPracticals
{
 
        struct PointStruct
        {
            // Fields of the structure.
            public int X;
            public int Y;

            // A custom constructor.
            public PointStruct(int xPos, int yPos)
            {
                X = xPos;
                Y = yPos;
            }

            // Add 1 to the (X, Y) position.
            public void Increment()
            {
                X++; Y++;
            }
            // Subtract 1 from the (X, Y) position.
            public void Decrement()
            {
                X--; Y--;
            }
            // Display the current position.
            public string Display()
            {
                string x = X.ToString();
                string y = Y.ToString();
            return "x="+x+" "+ "y="+y;
            }

        

    }
}
