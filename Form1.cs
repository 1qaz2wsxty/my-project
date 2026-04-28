using System;
using System.Windows.Forms;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;



namespace MQTTTest1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            mqttFactory = new MqttFactory();
        }

        private IMqttClient? mqttClient; // 声明为可为 null
        private bool isConnected = false;
        private MqttFactory mqttFactory; // 类级别的 MqttFactory

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            // 获取用户输入的MQTT连接参数
            string ServerAddress = serverAddress.Text;
            if (string.IsNullOrEmpty(ServerAddress))
            {
                MessageBox.Show("请输入服务器地址！");
                return;
            }

            int ServerPort;
            if (!int.TryParse(serverPort.Text, out ServerPort) || ServerPort < 1 || ServerPort > 65535)
            {
                MessageBox.Show("请输入有效的端口号！");
                return;
            }

            string DeviceId = deviceId.Text;
            if (string.IsNullOrEmpty(DeviceId))
            {
                MessageBox.Show("请输入设备ID！");
                return;
            }

            string Username = username.Text;
            string Password = password.Text;
            string Topic = topic.Text;

            // 创建MQTT客户端
            mqttClient = mqttFactory.CreateMqttClient();

            // 配置MQTT连接选项
            var mqttOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(ServerAddress, ServerPort)
                .WithCredentials(Username, Password)
                .WithClientId(DeviceId)
                .Build();

            // 连接到MQTT服务器
            ConnectToMQTT(mqttOptions, Topic);
        }

        private async void ConnectToMQTT(IMqttClientOptions mqttOptions, string topic) // 修改参数类型
        {
            try
            {
                if (mqttClient == null)
                {
                    MessageBox.Show("MQTT客户端未初始化！");
                    return;
                }

                await mqttClient.ConnectAsync(mqttOptions);
                isConnected = true;

                // 更新连接状态显示
                lblStatus.Text = "连接状态：已连接";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                // 订阅主题（可选）
                var subscribeOptions = mqttFactory.CreateSubscribeOptionsBuilder()
                    .WithTopicFilter(f => f.WithTopic(topic))
                    .Build();

                await mqttClient.SubscribeAsync(subscribeOptions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败: {ex.Message}");
                lblStatus.Text = "连接状态：未连接";
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}