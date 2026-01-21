namespace PlayerApp.Models;

public class Location
{
    public int X { get; set; }
    public int Y { get; set; }
        
    public override string ToString()
    {
        return $"{{ \"X\" : {X} , \"Y\" : {Y} }}";
    }

    public Location WithX(int x)
    {
        X = x;
        return this;
    }
    
    public Location WithY(int y)
    {
        Y = y;
        return this;
    }
}