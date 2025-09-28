using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Linq;
using System.Drawing;

namespace Meeting.Server
{
    public partial class ServerForm : Form
    {
        private TcpListener listener;
        private Dictionary<string, TcpClient> connectedClients = new Dictionary<string, TcpClient>();
        private List<string> bannedUsers = new List<string>(); // قائمة المستخدمين المحظورين
        private bool isRunning = false;
        private readonly object lockObject = new object();
        private readonly string ServerName = "SERVER";
        private BinaryFormatter formatter = new BinaryFormatter();
        private ContextMenuStrip userContextMenu;

        public ServerForm()
        {
            InitializeComponent();
            SetServerChatControlsEnabled(false);
            formatter.Binder = new SimpleBinder();
            InitializeUserContextMenu();
        }

        private void InitializeUserContextMenu()
        {
            userContextMenu = new ContextMenuStrip();
            ToolStripMenuItem kickMenuItem = new ToolStripMenuItem("طرد");
            kickMenuItem.Click += KickUser_Click;
            userContextMenu.Items.Add(kickMenuItem);

            ToolStripMenuItem banMenuItem = new ToolStripMenuItem("إيقاف مؤقت");
            banMenuItem.Click += BanUser_Click;
            userContextMenu.Items.Add(banMenuItem);

            ToolStripMenuItem unbanMenuItem = new ToolStripMenuItem("إلغاء الإيقاف");
            unbanMenuItem.Click += UnbanUser_Click;
            userContextMenu.Items.Add(unbanMenuItem);

            lstUsers.ContextMenuStrip = userContextMenu;
        }

        private void LogEvent(string message)
        {
            if (rchEvents.InvokeRequired)
            {
                rchEvents.Invoke(new Action<string>(LogEvent), message);
            }
            else
            {
                Color textColor = Color.White;
                string prefix = "";

                if (message.StartsWith("✔️") || message.StartsWith("✅"))
                {
                    textColor = Color.LightGreen;
                    prefix = "  ";
                }
                else if (message.StartsWith("🛑") || message.StartsWith("❌") || message.StartsWith("⚠️"))
                {
                    textColor = Color.Red;
                    prefix = "  ";
                }
                else if (message.StartsWith("👋"))
                {
                    textColor = Color.LightSalmon;
                    prefix = "  ";
                }
                else if (message.StartsWith("💬"))
                {
                    textColor = Color.LightBlue;
                    prefix = "  ";
                }
                else if (message.StartsWith("🔒"))
                {
                    textColor = Color.Fuchsia;
                    prefix = "  ";
                }
                else if (message.StartsWith("🖼️"))
                {
                    textColor = Color.LightYellow;
                    prefix = "  ";
                }
                else if (message.StartsWith("⚙️"))
                {
                    textColor = Color.Yellow;
                    prefix = "  ";
                }
                else
                {
                    textColor = Color.LightGray;
                    prefix = ">> ";
                }

                rchEvents.SelectionStart = rchEvents.TextLength;
                rchEvents.SelectionLength = 0;
                rchEvents.SelectionColor = textColor;
                rchEvents.AppendText($"{DateTime.Now.ToShortTimeString()}{prefix}{message}\n");
                rchEvents.SelectionColor = rchEvents.ForeColor;

                rchEvents.ScrollToCaret();
            }
        }

        private void SetServerChatControlsEnabled(bool enabled)
        {
            txtServerMessage.Enabled = enabled;
            btnSendServerMessage.Enabled = enabled;
            btnSendServerMessage.BackColor = enabled ? System.Drawing.Color.DarkSlateGray : System.Drawing.Color.Gray;
            chkShowUserList.Enabled = enabled;
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                StartServer();
            }
            else
            {
                StopServer();
            }
        }

        private void StartServer()
        {
            try
            {
                int port;
                if (!int.TryParse(txtPort.Text, out port) || port < 1024 || port > 65535)
                {
                    LogEvent("❌ رقم المنفذ غير صالح. يجب أن يكون بين 1024 و 65535.");
                    return;
                }
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                isRunning = true;
                btnStartStop.Text = "إيقاف الخادم";
                btnStartStop.BackColor = System.Drawing.Color.Crimson;
                txtPort.Enabled = false;
                SetServerChatControlsEnabled(true);
                LogEvent("✔️ الخادم قيد التشغيل وينتظر الاتصالات...");
                Thread listenThread = new Thread(new ThreadStart(ListenForClients));
                listenThread.IsBackground = true;
                listenThread.Start();
            }
            catch (Exception ex)
            {
                LogEvent($"❌ خطأ في تشغيل الخادم: {ex.Message}");
                isRunning = false;
                btnStartStop.Text = "تشغيل الخادم";
                btnStartStop.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
                txtPort.Enabled = true;
                SetServerChatControlsEnabled(false);
            }
        }

        private void StopServer()
        {
            isRunning = false;
            if (listener != null) listener.Stop();
            lock (lockObject)
            {
                foreach (var client in connectedClients.Values)
                {
                    if (client.Connected) client.Close();
                }
                connectedClients.Clear();
                lstUsers.Items.Clear();
            }
            btnStartStop.Text = "تشغيل الخادم";
            btnStartStop.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            txtPort.Enabled = true;
            SetServerChatControlsEnabled(false);
            LogEvent("🛑 الخادم متوقف.");
        }

        private void ListenForClients()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    LogEvent($"✅ اتصال جديد من {client.Client.RemoteEndPoint}");
                    Thread clientThread = new Thread(() => HandleClientComm(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.Interrupted)
                {
                    break;
                }
                catch (Exception ex)
                {
                    LogEvent($"❌ خطأ في الاستماع: {ex.Message}");
                    if (!isRunning) break;
                }
            }
        }

        private void HandleClientComm(TcpClient tcpClient)
        {
            NetworkStream clientStream = tcpClient.GetStream();
            string clientEndPoint = tcpClient.Client.RemoteEndPoint.ToString();
            string clientName = "غير معروف";

            try
            {
                int waitAttempts = 0;
                while (!clientStream.DataAvailable && tcpClient.Connected && waitAttempts < 100)
                {
                    Thread.Sleep(50);
                    waitAttempts++;
                }

                if (!clientStream.DataAvailable)
                {
                    LogEvent($"⚠️ فشل استقبال رسالة JOIN من {clientEndPoint} بعد الانتظار. تم قطع الاتصال.");
                    return;
                }

                Message initialMessage = (Message)formatter.Deserialize(clientStream);

                if (initialMessage.Type == "JOIN")
                {
                    clientName = initialMessage.SenderName;
                    if (IsUserBanned(clientName))
                    {
                        LogEvent($"❌ المستخدم {clientName} محظور. تم قطع الاتصال.");
                        SendMessageToClient(tcpClient, new Message("SYSTEM", ServerName, "تم حظرك من الخادم."));
                        return;
                    }

                    lock (lockObject)
                    {
                        if (connectedClients.ContainsKey(clientName))
                        {
                            LogEvent($"❌ المستخدم {clientName} حاول الانضمام من {clientEndPoint} (الاسم مكرر). تم قطع الاتصال.");
                            SendMessageToClient(tcpClient, new Message("SYSTEM", ServerName, "خطأ: اسم المستخدم هذا مستخدم بالفعل."));
                            return;
                        }
                        connectedClients.Add(clientName, tcpClient);
                    }

                    LogEvent($"👋 المستخدم {clientName} ({clientEndPoint}) انضم. عدد العملاء: {connectedClients.Count}");
                    BroadcastMessage(new Message("ANNOUNCE", ServerName, $"{clientName} انضم إلى الاجتماع."));
                    UpdateAndBroadcastUserList();
                }
                else
                {
                    LogEvent($"⚠️ تم قطع اتصال {clientEndPoint} (لم يرسل رسالة JOIN كأول رسالة).");
                    return;
                }

                while (isRunning && tcpClient.Connected)
                {
                    if (clientStream.DataAvailable)
                    {
                        Message receivedMessage = (Message)formatter.Deserialize(clientStream);

                        if (receivedMessage.Type == "CHAT")
                        {
                            LogEvent($"💬 عام من {receivedMessage.SenderName}: {receivedMessage.Content}");
                            BroadcastMessage(receivedMessage, tcpClient);
                        }
                        else if (receivedMessage.Type == "PRIVATE_CHAT")
                        {
                            string contentLog = string.IsNullOrEmpty(receivedMessage.Content) ? "(صورة)" : receivedMessage.Content;
                            LogEvent($"🔒 خاص من {receivedMessage.SenderName} إلى {receivedMessage.RecipientName}");
                            SendPrivateMessage(receivedMessage);
                        }
                        else if (receivedMessage.Type == "DISCONNECT")
                        {
                            LogEvent($"👋 المستخدم {receivedMessage.SenderName} طلب قطع الاتصال.");
                            break;
                        }
                    }
                    else
                    {
                        Thread.Sleep(50);
                    }
                }
            }
            catch (IOException ex)
            {
                LogEvent($"⚠️ خطأ I/O مع {clientName} ({clientEndPoint}): {ex.Message}");
            }
            catch (System.Runtime.Serialization.SerializationException ex)
            {
                LogEvent($"❌ خطأ تسلسل البيانات مع {clientName} ({clientEndPoint}): {ex.Message}. قد يكون العميل يرسل بيانات غير صالحة.");
            }
            catch (Exception ex)
            {
                LogEvent($"❌ خطأ غير متوقع مع {clientName} ({clientEndPoint}): {ex.Message}");
            }
            finally
            {
                if (tcpClient != null && tcpClient.Connected) tcpClient.Close();
                lock (lockObject)
                {
                    if (clientName != "غير معروف" && connectedClients.ContainsKey(clientName))
                    {
                        connectedClients.Remove(clientName);
                    }
                }
                if (clientName != "غير معروف" && !IsUserBanned(clientName))
                {
                    LogEvent($"👋 تم قطع اتصال {clientName} ({clientEndPoint}). عدد العملاء الحالي: {connectedClients.Count}");
                    BroadcastMessage(new Message("ANNOUNCE", ServerName, $"{clientName} غادر الاجتماع."));
                }
                UpdateAndBroadcastUserList();
            }
        }

        private void SendPrivateMessage(Message privateMessage)
        {
            string recipient = privateMessage.RecipientName;
            string sender = privateMessage.SenderName;

            lock (lockObject)
            {
                if (connectedClients.ContainsKey(recipient))
                {
                    TcpClient recipientClient = connectedClients[recipient];
                    SendMessageToClient(recipientClient, privateMessage);
                    LogEvent($"✅ تم توجيه رسالة خاصة بنجاح من {sender} إلى {recipient}.");
                }
                else
                {
                    LogEvent($"❌ فشل توجيه رسالة خاصة إلى {recipient} (غير متصل).");
                    Message failureMessage = new Message("SYSTEM", ServerName, $"خطأ: المستخدم {recipient} غير متصل أو غير موجود.");
                    if (connectedClients.ContainsKey(sender))
                    {
                        SendMessageToClient(connectedClients[sender], failureMessage);
                    }
                }

                if (connectedClients.ContainsKey(sender))
                {
                    SendMessageToClient(connectedClients[sender], privateMessage);
                }
            }
        }

        private void SendMessageToClient(TcpClient client, Message message)
        {
            byte[] buffer;
            using (var stream = new MemoryStream())
            {
                formatter.Serialize(stream, message);
                buffer = stream.ToArray();
            }

            try
            {
                NetworkStream clientStream = client.GetStream();
                clientStream.Write(buffer, 0, buffer.Length);
                clientStream.Flush();
            }
            catch (Exception ex)
            {
                LogEvent($"⚠️ فشل الإرسال لعميل محدد {client.Client.RemoteEndPoint}: {ex.Message}");
            }
        }

        private void BroadcastMessage(Message message, TcpClient excludeClient = null)
        {
            byte[] buffer;
            using (var stream = new MemoryStream())
            {
                formatter.Serialize(stream, message);
                buffer = stream.ToArray();
            }

            lock (lockObject)
            {
                List<string> clientsToRemove = new List<string>();
                foreach (var kvp in connectedClients)
                {
                    string clientName = kvp.Key;
                    TcpClient client = kvp.Value;

                    if (client != excludeClient && client.Connected)
                    {
                        try
                        {
                            NetworkStream clientStream = client.GetStream();
                            clientStream.Write(buffer, 0, buffer.Length);
                            clientStream.Flush();
                        }
                        catch
                        {
                            client.Close();
                            clientsToRemove.Add(clientName);
                            LogEvent($"⚠️ فشل الإرسال إلى عميل {clientName} (تمت إزالته).");
                        }
                    }
                }

                foreach (string name in clientsToRemove)
                {
                    connectedClients.Remove(name);
                }

                if (clientsToRemove.Count > 0)
                {
                    UpdateAndBroadcastUserList();
                }
            }
        }

        private void UpdateAndBroadcastUserList()
        {
            if (lstUsers.InvokeRequired)
            {
                lstUsers.Invoke(new Action(UpdateAndBroadcastUserList));
                return;
            }

            lock (lockObject)
            {
                lstUsers.Items.Clear();
                foreach (string name in connectedClients.Keys)
                {
                    lstUsers.Items.Add(name);
                }

                if (chkShowUserList.Checked)
                {
                    List<string> userNames = connectedClients.Keys.ToList();
                    Message listMessage = new Message("USER_LIST_UPDATE", ServerName, userList: userNames);
                    SendListUpdate(listMessage);
                }
                else
                {
                    Message listMessage = new Message("USER_LIST_UPDATE", ServerName, userList: new List<string>());
                    SendListUpdate(listMessage);
                }
            }
        }

        private void SendListUpdate(Message listMessage)
        {
            byte[] buffer;
            using (var stream = new MemoryStream())
            {
                formatter.Serialize(stream, listMessage);
                buffer = stream.ToArray();
            }

            lock (lockObject)
            {
                for (int i = 0; i < connectedClients.Values.Count; i++)
                {
                    TcpClient client = connectedClients.Values.ElementAt(i);
                    try
                    {
                        NetworkStream clientStream = client.GetStream();
                        clientStream.Write(buffer, 0, buffer.Length);
                        clientStream.Flush();
                    }
                    catch
                    {
                        // يتم التعامل مع الخطأ في BroadcastMessage
                    }
                }
            }
        }

        private void btnSendServerMessage_Click(object sender, EventArgs e)
        {
            SendServerMessage();
        }

        private void SendServerMessage()
        {
            string content = txtServerMessage.Text.Trim();
            if (string.IsNullOrEmpty(content) || !isRunning) return;

            Message serverMessage = new Message("SYSTEM", ServerName, $"[الخادم]: {content}");
            BroadcastMessage(serverMessage);

            LogEvent($"✅ الخادم أرسل: {content}");

            txtServerMessage.Clear();
        }

        private void txtServerMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendServerMessage();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void chkShowUserList_CheckedChanged(object sender, EventArgs e)
        {
            if (isRunning)
            {
                LogEvent($"⚙️ تم تغيير خيار عرض القائمة إلى: {chkShowUserList.Checked}");
                UpdateAndBroadcastUserList();
            }
        }

        // --- دوال التحكم الجديدة ---

        private void KickUser_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem != null)
            {
                string userName = lstUsers.SelectedItem.ToString();
                KickUser(userName, "تم طردك من قبل الخادم.");
            }
        }

        private void BanUser_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem != null)
            {
                string userName = lstUsers.SelectedItem.ToString();
                BanUser(userName);
            }
        }

        private void UnbanUser_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem != null)
            {
                string userName = lstUsers.SelectedItem.ToString();
                UnbanUser(userName);
            }
        }

        private void KickUser(string userName, string reason)
        {
            lock (lockObject)
            {
                if (connectedClients.ContainsKey(userName))
                {
                    TcpClient clientToKick = connectedClients[userName];
                    try
                    {
                        SendMessageToClient(clientToKick, new Message("SYSTEM", ServerName, $"❌ تم طردك: {reason}"));
                        clientToKick.Close();
                        LogEvent($"🛑 تم طرد المستخدم {userName}.");
                    }
                    catch (Exception ex)
                    {
                        LogEvent($"❌ فشل طرد المستخدم {userName}: {ex.Message}");
                    }
                }
                else
                {
                    LogEvent($"⚠️ المستخدم {userName} غير متصل.");
                }
            }
        }

        private void BanUser(string userName)
        {
            lock (lockObject)
            {
                if (!bannedUsers.Contains(userName))
                {
                    bannedUsers.Add(userName);
                    LogEvent($"🛑 تم إيقاف المستخدم {userName} مؤقتًا. لن يتمكن من إعادة الاتصال.");
                    KickUser(userName, "تم إيقافك مؤقتًا من الخادم.");
                }
                else
                {
                    LogEvent($"⚠️ المستخدم {userName} محظور بالفعل.");
                }
            }
        }

        private void UnbanUser(string userName)
        {
            lock (lockObject)
            {
                if (bannedUsers.Contains(userName))
                {
                    bannedUsers.Remove(userName);
                    LogEvent($"✅ تم إلغاء إيقاف المستخدم {userName}. يمكنه الآن الانضمام مجددًا.");
                }
                else
                {
                    LogEvent($"⚠️ المستخدم {userName} ليس محظورًا.");
                }
            }
        }

        private bool IsUserBanned(string userName)
        {
            lock (lockObject)
            {
                return bannedUsers.Contains(userName);
            }
        }
    }
}