namespace MyBookStore.Communication.Responses
{
    public class ResponseRegisterBookJson
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public int Price { get; set; }

        public int Stock { get; set; }
    }
}
