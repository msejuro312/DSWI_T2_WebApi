namespace DSW1_T2_SejuroAlfaroWebApi.Models
{
    public class ApiResponse<T>
    {
        public string message { get; set; }
        public bool success { get; set; }
        public T data { get; set; }
    }
}
