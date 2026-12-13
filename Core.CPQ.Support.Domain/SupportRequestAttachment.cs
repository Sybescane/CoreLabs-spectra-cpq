namespace Core.CPQ.Support.Domain;

public class SupportRequestAttachment
{
    public Guid Id { get; private set; }

    public string FileName { get; private set; }
    public string ObjectName { get; private set; }
    public string BucketName { get; private set; }

    public SupportRequestAttachment(string fileName, string objectName, string bucketName)
    {
        Id = Guid.NewGuid();
        FileName = fileName;
        ObjectName = objectName;
        BucketName = bucketName;
    }

    internal SupportRequestAttachment(Guid id, string fileName, string objectName, string bucketName)
    {
        Id = id;
        FileName = fileName;
        ObjectName = objectName;
        BucketName = bucketName;
    }
}
