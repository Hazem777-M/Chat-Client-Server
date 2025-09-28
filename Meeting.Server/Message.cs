using System;
using System.Collections.Generic;

[Serializable]
public class Message
{
    public string Type { get; set; }
    public string SenderName { get; set; }
    public string Content { get; set; }
    public string RecipientName { get; set; }
    public List<string> UserList { get; set; }
    public byte[] ImageData { get; set; }

    // دالة بانية واحدة شاملة لجميع أنواع الرسائل
    public Message(string type, string senderName, string content = null, string recipientName = null, byte[] imageData = null, List<string> userList = null)
    {
        Type = type;
        SenderName = senderName;
        Content = content;
        RecipientName = recipientName;
        ImageData = imageData;
        UserList = userList;
    }
}