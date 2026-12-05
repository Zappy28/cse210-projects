class Passenger
{
    private string _passengerId;
    private string _name;
    private string _email; 

    public Passenger(string passengerId, string name, string email)
    {
        _passengerId = passengerId;
        _name = name;
        _email = email;
    }

    public string GetId()
    {
        return _passengerId;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDisplayString()
    {
        return $"{_passengerId} - {_name} - {_email}";
    }
}