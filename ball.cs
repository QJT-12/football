using Raylib_cs; 

namespace Ball
{
    class FootBall
    {
        //position
        public float x;
        public float y;
        //speed
        public float speedx;
        public float speedy;

        public void moveball()
        {
            //MOVE THE BALL
            //DISTANCE = SPEED + TIME 
            float distancex = speedx * Raylib.GetFrameTime();
            float distancey = speedy * Raylib.GetFrameTime();
            //update the position of the ball
            x += distancex;
            y += distancey;

            //bounce from bottom
            if ((y + 50) > 400)
            {
                speedy = -speedy;
            }            //bounce from top
            if ((y - 50) < 0)
            {
                speedy = -speedy;
            }
            //BOUNCE FROM RIGHT
            if ((x + 50) > 1200)
            {
                speedx = -speedx;
            }

            //bounce from left 
            if ((x + 50) < 0)
            {
                speedx = -speedx;

            }
        }
    }
}


