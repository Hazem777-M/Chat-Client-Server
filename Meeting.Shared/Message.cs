using System;

// [Serializable] ضرورية لتحويل الكائن إلى بايتات والعكس (Serialization)
[Serializable]
public class Message
{
    // نوع الرسالة (JOIN, CHAT, DISCONNECT, ANNOUNCE)
    public string Type { get; set; }

    // اسم المرسل
    public string SenderName { get; set; }

    // محتوى الرسالة
    public string Content { get; set; }

    public Message(string type, string senderName, string content)
    {
        Type = type;
        SenderName = senderName;
        Content = content;
    }
}