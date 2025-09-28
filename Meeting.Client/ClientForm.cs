using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Drawing;

namespace Meeting.Client
{
    public partial class ClientForm : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private bool isConnected = false;
        private Thread receiveThread;
        private BinaryFormatter formatter = new BinaryFormatter();
        private string userName;
        private string privateRecipient = null;

        public ClientForm()
        {
            InitializeComponent();
            formatter.Binder = new SimpleBinder();
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                txtUsername.Text = "Guest" + new Random().Next(10, 99);
            }
            SetChatControlsEnabled(false);
            SetPrivateChatControlsEnabled(false);
            rchChatHistory.ReadOnly = true;
        }

        private void SetPrivateChatControlsEnabled(bool enabled)
        {
            lstUsers.Visible = enabled;
            txtPrivateMessage.Visible = enabled;
            btnSendPrivate.Visible = enabled;
            lblPrivateRecipient.Visible = enabled;
            lblPrivateRecipient.Text = "خاص إلى: (لا يوجد)";
            privateRecipient = null;

            if (enabled)
            {
                rchChatHistory.Location = new System.Drawing.Point(190, 110);
                rchChatHistory.Size = new System.Drawing.Size(490, 310);
                txtMessage.Location = new System.Drawing.Point(190, 430);
                txtMessage.Size = new System.Drawing.Size(400, 38);
                btnSend.Location = new System.Drawing.Point(596, 430);
                btnSelectImage.Visible = true;
            }
            else
            {
                rchChatHistory.Location = new System.Drawing.Point(12, 110);
                rchChatHistory.Size = new System.Drawing.Size(668, 310);
                txtMessage.Location = new System.Drawing.Point(12, 430);
                txtMessage.Size = new System.Drawing.Size(578, 38);
                btnSend.Location = new System.Drawing.Point(596, 430);
                btnSelectImage.Visible = false;
            }
        }

        private void SetChatControlsEnabled(bool enabled)
        {
            txtMessage.Enabled = enabled;
            btnSend.Enabled = enabled;
            btnSend.BackColor = enabled ? System.Drawing.Color.MediumSeaGreen : System.Drawing.Color.Gray;
            btnSelectImage.Enabled = enabled;
            btnSelectImage.BackColor = enabled ? System.Drawing.Color.FromArgb(0, 122, 204) : System.Drawing.Color.Gray;

            txtServerIP.Enabled = !enabled;
            txtPort.Enabled = !enabled;
            txtUsername.Enabled = !enabled;

            btnConnect.Text = enabled ? "قطع الاتصال" : "اتصال";
            btnConnect.BackColor = enabled ? System.Drawing.Color.Crimson : System.Drawing.Color.FromArgb(0, 122, 204);
        }

        private void LogChat(string message, string type, string sender = null)
        {
            if (rchChatHistory.InvokeRequired)
            {
                rchChatHistory.Invoke(new Action<string, string, string>(LogChat), message, type, sender);
            }
            else
            {
                Color textColor = Color.LightGray;
                string formattedMessage;
                string timeStamp = DateTime.Now.ToShortTimeString();

                if (type == "ANNOUNCE" || type == "SYSTEM")
                {
                    textColor = Color.Yellow;
                    formattedMessage = $"*** {message} ***";
                }
                else if (type == "PRIVATE_CHAT")
                {
                    textColor = Color.Fuchsia;
                    if (sender == userName)
                    {
                        formattedMessage = $"{timeStamp} | 🔒 إلى {privateRecipient}: {message}";
                    }
                    else
                    {
                        formattedMessage = $"{timeStamp} | 🔒 من {sender}: {message}";
                    }
                }
                else // CHAT
                {
                    if (sender == null || sender == userName)
                    {
                        textColor = Color.MediumAquamarine;
                        formattedMessage = $"{timeStamp} | أنت: {message}";
                    }
                    else
                    {
                        textColor = Color.LightBlue;
                        formattedMessage = $"{timeStamp} | {sender}: {message}";
                    }
                }

                rchChatHistory.SelectionStart = rchChatHistory.TextLength;
                rchChatHistory.SelectionLength = 0;
                rchChatHistory.SelectionColor = textColor;
                rchChatHistory.AppendText($"{formattedMessage}\n");
                rchChatHistory.SelectionColor = rchChatHistory.ForeColor;
                rchChatHistory.ScrollToCaret();
            }
        }

        // 🖼️ دالة جديدة لعرض الصورة في مربع الدردشة
        private void DisplayImageInChat(byte[] imageData, string sender)
        {
            if (rchChatHistory.InvokeRequired)
            {
                rchChatHistory.Invoke(new Action<byte[], string>(DisplayImageInChat), imageData, sender);
                return;
            }

            try
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    Image img = Image.FromStream(ms);
                    Clipboard.SetImage(img);
                    rchChatHistory.SelectionStart = rchChatHistory.TextLength;
                    rchChatHistory.SelectionLength = 0;
                    rchChatHistory.ReadOnly = false;
                    rchChatHistory.Paste();
                    rchChatHistory.ReadOnly = true;
                    rchChatHistory.AppendText("\n");

                    if (sender != userName)
                    {
                        LogChat($"تم استلام صورة من {sender}", "IMAGE_CHAT", sender);
                    }
                    else
                    {
                        LogChat($"تم إرسال صورة", "IMAGE_CHAT", userName);
                    }
                }
            }
            catch (Exception ex)
            {
                LogChat($"❌ فشل عرض الصورة: {ex.Message}", "SYSTEM");
            }
            rchChatHistory.ScrollToCaret();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                ConnectToServer();
            }
            else
            {
                DisconnectFromServer();
            }
        }

        private void ConnectToServer()
        {
            try
            {
                string ip = txtServerIP.Text;
                int port;
                userName = txtUsername.Text.Trim();

                if (string.IsNullOrEmpty(ip) || !int.TryParse(txtPort.Text, out port) || port < 1024 || port > 65535 || string.IsNullOrEmpty(userName))
                {
                    MessageBox.Show("الرجاء إدخال بيانات اتصال صالحة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                client = new TcpClient();
                client.Connect(ip, port);
                stream = client.GetStream();
                isConnected = true;
                SetChatControlsEnabled(true);
                LogChat($"تم الاتصال بالخادم على {ip}:{port}", "SYSTEM");

                SendMessage(new Message("JOIN", userName, ""));
                receiveThread = new Thread(new ThreadStart(ReceiveMessages));
                receiveThread.IsBackground = true;
                receiveThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل الاتصال: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isConnected = false;
                SetChatControlsEnabled(false);
                SetPrivateChatControlsEnabled(false);
            }
        }

        private void DisconnectFromServer()
        {
            if (isConnected)
            {
                try
                {
                    SendMessage(new Message("DISCONNECT", userName, ""));
                    stream?.Close();
                    client?.Close();
                    isConnected = false;
                    receiveThread?.Abort();
                    SetChatControlsEnabled(false);
                    SetPrivateChatControlsEnabled(false);
                    LogChat("تم قطع الاتصال بالخادم.", "SYSTEM");
                }
                catch { }
            }
        }

        private void ReceiveMessages()
        {
            while (isConnected)
            {
                try
                {
                    if (stream.DataAvailable)
                    {
                        Message receivedMessage = (Message)formatter.Deserialize(stream);
                        if (receivedMessage.Type == "CHAT")
                        {
                            if (receivedMessage.ImageData != null)
                            {
                                DisplayImageInChat(receivedMessage.ImageData, receivedMessage.SenderName);
                            }
                            else
                            {
                                LogChat(receivedMessage.Content, "CHAT", receivedMessage.SenderName);
                            }
                        }
                        else if (receivedMessage.Type == "ANNOUNCE")
                        {
                            LogChat(receivedMessage.Content, "ANNOUNCE");
                        }
                        else if (receivedMessage.Type == "SYSTEM")
                        {
                            LogChat(receivedMessage.Content, "SYSTEM");
                        }
                        else if (receivedMessage.Type == "USER_LIST_UPDATE")
                        {
                            UpdateUserList(receivedMessage.UserList);
                        }
                        else if (receivedMessage.Type == "PRIVATE_CHAT")
                        {
                            if (receivedMessage.ImageData != null)
                            {
                                LogChat($"🖼️ رسالة خاصة من {receivedMessage.SenderName}", "PRIVATE_CHAT", receivedMessage.SenderName);
                                DisplayImageInChat(receivedMessage.ImageData, receivedMessage.SenderName);
                            }
                            else
                            {
                                LogChat(receivedMessage.Content, "PRIVATE_CHAT", receivedMessage.SenderName);
                            }
                        }
                    }
                    else
                    {
                        Thread.Sleep(50);
                    }
                }
                catch (IOException)
                {
                    if (isConnected)
                    {
                        LogChat("فقد الاتصال بالخادم. سيتم قطع الاتصال.", "SYSTEM");
                        this.Invoke(new Action(DisconnectFromServer));
                    }
                    break;
                }
                catch (ThreadAbortException)
                {
                    Thread.ResetAbort();
                    break;
                }
                catch (Exception ex)
                {
                    LogChat($"❌ خطأ في استقبال الرسالة: {ex.Message}", "SYSTEM");
                    if (!isConnected) break;
                }
            }
        }

        private void UpdateUserList(List<string> userList)
        {
            if (lstUsers.InvokeRequired)
            {
                lstUsers.Invoke(new Action<List<string>>(UpdateUserList), userList);
                return;
            }

            lstUsers.Items.Clear();
            if (userList != null && userList.Count > 0)
            {
                SetPrivateChatControlsEnabled(true);
                foreach (string user in userList)
                {
                    if (user != userName)
                    {
                        lstUsers.Items.Add(user);
                    }
                }
            }
            else
            {
                SetPrivateChatControlsEnabled(false);
            }
        }

        private void lstUsers_DoubleClick(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem != null)
            {
                string selectedUser = lstUsers.SelectedItem.ToString();
                if (selectedUser == userName)
                {
                    MessageBox.Show("لا يمكنك إرسال رسالة خاصة لنفسك من هنا.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                privateRecipient = selectedUser;
                lblPrivateRecipient.Text = $"خاص إلى: {selectedUser}";
                txtPrivateMessage.Focus();
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessageFromUI();
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendMessageFromUI();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void SendMessageFromUI()
        {
            string content = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(content) || !isConnected) return;
            Message chatMessage = new Message("CHAT", userName, content);
            SendMessage(chatMessage);
            LogChat(content, "CHAT", userName);
            txtMessage.Clear();
        }

        private void btnSendPrivate_Click(object sender, EventArgs e)
        {
            SendPrivateMessageFromUI();
        }

        private void txtPrivateMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendPrivateMessageFromUI();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void SendPrivateMessageFromUI()
        {
            string content = txtPrivateMessage.Text.Trim();
            if (string.IsNullOrEmpty(content) || !isConnected || privateRecipient == null)
            {
                if (string.IsNullOrEmpty(content))
                {
                    MessageBox.Show("الرجاء كتابة رسالة خاصة لإرسالها.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (privateRecipient == null)
                {
                    MessageBox.Show("الرجاء اختيار مستخدم لإرسال رسالة خاصة إليه.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }
            Message privateChatMessage = new Message("PRIVATE_CHAT", userName, content, privateRecipient);
            SendMessage(privateChatMessage);
            LogChat(content, "PRIVATE_CHAT", userName);
            txtPrivateMessage.Clear();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] imageData = File.ReadAllBytes(ofd.FileName);
                        if (imageData.Length > 0)
                        {
                            Message imageMessage = null;
                            if (privateRecipient != null)
                            {
                                imageMessage = new Message("PRIVATE_CHAT", userName, null, privateRecipient, imageData);
                            }
                            else
                            {
                                imageMessage = new Message("CHAT", userName, null, null, imageData);
                            }

                            SendMessage(imageMessage);
                            DisplayImageInChat(imageData, userName);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"فشل تحميل الصورة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SendMessage(Message message)
        {
            try
            {
                if (stream != null && client.Connected)
                {
                    formatter.Serialize(stream, message);
                    stream.Flush();
                }
            }
            catch (Exception ex)
            {
                LogChat($"فشل إرسال الرسالة: {ex.Message}", "SYSTEM");
            }
        }

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DisconnectFromServer();
        }

        private void ClientForm_Load(object sender, EventArgs e)
        {
            rchChatHistory.ReadOnly = true;
        }
    }

    public class SimpleBinder : System.Runtime.Serialization.SerializationBinder
    {
        public override Type BindToType(string assemblyName, string typeName)
        {
            Type typeToDeserialize = null;
            string currentAssembly = System.Reflection.Assembly.GetExecutingAssembly().FullName;
            string clientAssembly = "Meeting.Client,";
            string serverAssembly = "Meeting.Server,";

            if (assemblyName.StartsWith(clientAssembly) || assemblyName.StartsWith(serverAssembly))
            {
                typeToDeserialize = Type.GetType(typeName + ", " + currentAssembly);
            }
            return typeToDeserialize;
        }
    }
}