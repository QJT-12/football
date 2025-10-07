//program.cs
using Raylib_cs;
using Ball;
using System.Dynamic;
using Field;




Player testplayer = new Player(200, 200);

List<Player> defence = new List<Player>()
{
    new Player (100,100),
    new Player (100,250),
    new Player (100,400),
    new Player (100,600),

};

List<Player> midfield = new List<Player>()
{
    new Player (300,200),
    new Player (300,350),
    new Player (300,500),
};

List<Player> attack = new List<Player>()
{
    new Player (500,100),
    new Player (500,350),
    new Player (500,600),
};


//CREATE THE BALL
FootBall gameball = new FootBall();
gameball.x = 400;
gameball.y = 200;
gameball.speedx = 50;
gameball.speedy = 100;
int width = 1200;
int height = 771;
//CREATE THE WINDOW
Raylib.InitWindow(width, height, "mygame");

//raylib texture of pitch
Texture2D footballpicth = Raylib.LoadTexture("41290rezisemoja.jpg");


//kickball
void kickball(List <Player> typeofplayers, int numberoftheplayers)
{
  for (int i = 0; i < 4; i += 1)
    {
        //check if our players hit the ball
        bool answer = Raylib.CheckCollisionCircleRec(new System.Numerics.Vector2(gameball.x, gameball.y), 50, defence[i].rect);
        if (answer == true)
        {
            //todo: kick the ball
            //step 1 :direction
            System.Numerics.Vector2 direction = new System.Numerics.Vector2(gameball.y - defence[i].rect.X, gameball.x - defence[i].rect.Y);
            //step 2: normalizing the direction
            double distance = Math.Sqrt(direction.X * direction.Y + direction.X * direction.Y);
            direction.X = (float)(direction.X / distance);
            direction.Y = (float)(direction.Y / distance);
            //step 3: kick the ball in the opppostie direction
            int kickspeed = 40;
            gameball.speedx = direction.X * kickspeed;
            gameball.speedy = direction.Y * kickspeed;
            //step 4 : move the ball just outiside the player
            // PLAYERX + WIDTH+ BALL
            float playercenterX = typeofplayers[i].rect.X + 25;
            float pushDistance = 40;

            gameball.x = playercenterX + (pushDistance + 25) * direction.X;
            float playercentery = typeofplayers[i].rect.Y + 25;
            gameball.y = playercentery + (pushDistance + 25) * direction.Y;
        }
    }  
}

//CREATE THE GOAL POSTS
Rectangle leftgoalpost = new Rectangle(0, 150, 30, 100);
Rectangle rightgoalpost = new Rectangle(1170, 150, 30, 100);



//keep the game alive by running a forever loop
while (!Raylib.WindowShouldClose())  //delete close button
{
    kickball(defence, 4);
    kickball(midfield, 3);
    kickball(attack, 3);
    //detect collision for left goal post
    bool isleftposthit = Raylib.CheckCollisionCircleRec(new System.Numerics.Vector2(gameball.x, gameball.y), 50, leftgoalpost);
    if (isleftposthit == true)
    {
        Console.WriteLine("LEFT GOAL");
        gameball.x = width / 2; //reset the ball to the center
        gameball.y = height / 2; //reset the ball to the center
    }
    //detect collision for right goal post
    bool isrightposthit = Raylib.CheckCollisionCircleRec(new System.Numerics.Vector2(gameball.x, gameball.y), 50, rightgoalpost);
    if (isrightposthit == true)
    {
        Console.WriteLine("RIGHT GOAL");
        gameball.x = width / 2; //reset the ball to the center
        gameball.y = height / 2; //reset the ball to the center
    }

    Raylib.BeginDrawing();
    //anything we want to draw goes here
    Raylib.ClearBackground(Color.Green);

    //pitch
    Raylib.DrawTexture(footballpicth, 0, 0, Color.White);

    //draw cirlce
    Raylib.DrawCircle((int)gameball.x, (int)gameball.y, 50, Color.Black);

    //drawing the goalposts
    Raylib.DrawRectangleRec(leftgoalpost, Color.White);
    Raylib.DrawRectangleRec(rightgoalpost, Color.White);

    //draw the defenders
    Raylib.DrawRectangleRec(defence[0].rect, Color.Blue);
    Raylib.DrawRectangleRec(defence[1].rect, Color.Blue);
    Raylib.DrawRectangleRec(defence[2].rect, Color.Blue);
    Raylib.DrawRectangleRec(defence[3].rect, Color.Blue);

    //draw the midfielders
    Raylib.DrawRectangleRec(midfield[0].rect, Color.Blue);
    Raylib.DrawRectangleRec(midfield[1].rect, Color.Blue);
    Raylib.DrawRectangleRec(midfield[2].rect, Color.Blue);

    //draw the attack
    Raylib.DrawRectangleRec(attack[0].rect, Color.Blue);
    Raylib.DrawRectangleRec(attack[1].rect, Color.Blue);
    Raylib.DrawRectangleRec(attack[2].rect, Color.Blue);

    Raylib.EndDrawing();

    gameball.moveball();


    //  DETECT THE INUPUT
    //move up
    if (Raylib.IsKeyDown(KeyboardKey.W))
    {
        if (defence[0].rect.Y > 0)

        {
            for (int i = 0; i < 4; i += 1)
            {
                defence[i].rect.Y -= 1;
            }
        }
        //midfield
        if (midfield[0].rect.Y > 0)
        {
            for (int i = 0; i < 3; i += 1)
            {
                midfield[i].rect.Y -= 1;
            }
        }
        //Attack
        if (attack[0].rect.Y > 0)
        {
            for (int i = 0; i < 3; i += 1)
            {
                attack[i].rect.Y -= 1;
            }
        }
    }
    //MOVE DOWN

    if (Raylib.IsKeyDown(KeyboardKey.S))
    {
        if (defence[3].rect.Y < 721)
        {
            for (int i = 0; i < 4; i += 1)
            {
                defence[i].rect.Y += 1;
            }
        }

        //midfield
        if (midfield[2].rect.Y < 721)
        {
            for (int i = 0; i < 3; i += 1)
            {
                midfield[i].rect.Y += 1;
            }
        }
        //attack
        if (attack[2].rect.Y < 721)
        {
            for (int i = 0; i < 3; i += 1)
            {
                attack[i].rect.Y += 1;
            }
        }
    }
    
}

