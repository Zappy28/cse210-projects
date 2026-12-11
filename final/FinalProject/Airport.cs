public class Airport
{
    private string _code;
    private string _name;
    private string _city;

    public Airport(string code, string name, string city)
    {
        _code = code;
        _name = name;
        _city = city;
    }

    public string GetCode()
    {
        return _code;
    }

    public string GetDisplayString()
    {
        return $"{_code} - {_name} ({_city})";
    }
}