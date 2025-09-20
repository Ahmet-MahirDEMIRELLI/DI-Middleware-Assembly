var builder = new Builder(new Hammer(), new Nail());
builder.BuildHouse();

class Hammer  // dependency
{
    public void Use()
    {
        Console.WriteLine("Çekiş kullanıldı");
    }
}

class Nail  // dependency
{
    public void Use()
    {
        Console.WriteLine("Çivi kullanıldı");
    }
}

class Builder
{
    Hammer _hammer;
    Nail _nail;

    public Builder(Hammer hammer, Nail nail)  // dependency injection
    {
        _hammer = hammer;
        _nail = nail;
    }

    public void BuildHouse()
    {
        _hammer.Use();
        _nail.Use();
        Console.WriteLine("Ev inşa edildi");
        Console.ReadLine();
    }
}
