namespace MyBookStore.Communication.Requests
{
    public class RequestRegisterBookJson
    {
        required public string Title { get; set; }

        required public string Author { get; set; }

        required public string Gender { get; set; }

        required public int Price { get; set; }

        required public int Stock { get; set; }
    }
}
