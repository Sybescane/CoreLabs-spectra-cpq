namespace Core.CPQ.Framework.FileStorage
{
    public class MinioStorageSettings
    {
        public required string Endpoint { get; set; }
        public required string AccessKey { get; set; }
        public required string SecretKey { get; set; }
        public bool UseSSL { get; set; }
        public required string PublicEndpoint { get; set; }
        public string[] Buckets { get; set; } = [];
    }
}
