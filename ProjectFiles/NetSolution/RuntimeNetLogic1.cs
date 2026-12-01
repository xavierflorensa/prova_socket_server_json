#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.HMIProject;
using FTOptix.UI;
using FTOptix.NativeUI;
using FTOptix.Core;
using FTOptix.CoreBase;
using FTOptix.NetLogic;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.IO.Pipes;
using System.IO;
using System.Text;
using System.Diagnostics;
using FTOptix.CommunicationDriver;
using FTOptix.MicroController;
using FTOptix.WebUI;
using FTOptix.RAEtherNetIP;
#endregion
public class RuntimeNetLogic1 : FTOptix.NetLogic.BaseNetLogic
{ 

    [ExportMethod]
    public void SocketServer_listen(
        NodeId textboxNodeId,
        NodeId textboxNodeId2,
        NodeId textboxNodeId3,
        NodeId textboxNodeId4,
        NodeId textboxNodeId5,
        NodeId textboxNodeId6
        )
    {
        var textbox = InformationModel.Get<TextBox>(textboxNodeId);
        var textbox2 = InformationModel.Get<TextBox>(textboxNodeId2);
        var textbox3 = InformationModel.Get<TextBox>(textboxNodeId3);
        var textbox4 = InformationModel.Get<TextBox>(textboxNodeId4);
        var textbox5 = InformationModel.Get<TextBox>(textboxNodeId5);
        var textbox6 = InformationModel.Get<TextBox>(textboxNodeId6);

        
        textbox.Text = "A button has been pressed";
        Log.Info("A button has been pressed");
        TcpListener listener = new TcpListener(System.Net.IPAddress.Any, 2000);
        listener.Start();
        textbox.Text = "Waiting for a connection.";
        Log.Info("Waiting for a connection.");
        while (true)
        {
            using (TcpClient client = listener.AcceptTcpClient())
            {
                var clientRemoteIP = client.Client.RemoteEndPoint;
                Log.Info(clientRemoteIP.ToString());
                textbox.Text = "Client accepted from IP " + clientRemoteIP.ToString();
                Log.Info("Client accepted.");

                using (NetworkStream stream = client.GetStream())
                using (StreamWriter sw = new StreamWriter(stream))
                {
                    byte[] buffer = new byte[1024];
                    while (true)
                    {
                        try
                        {
                            int recv = stream.Read(buffer, 0, buffer.Length);
                            if (recv == 0)
                                break;

                            string request = System.Text.Encoding.UTF8.GetString(buffer, 0, recv);
                            textbox2.FontSize = 40;
                            textbox2.Text = request;
                            Log.Info("request received: " + request);
                            textbox3.Text = $"{{PLCvariable1:{textbox4.Text},PLCvariable2:{textbox5.Text},PLCvariable3:{textbox6.Text}}}";
                            sw.WriteLine(textbox3.Text);
                            sw.Flush();
                        }
                        catch (Exception e)
                        {
                            Log.Info("Something went wrong: " + e.ToString());
                            sw.WriteLine(e.ToString());
                            sw.Flush();
                            break;
                        }
                    }
                }
            }
        }
    }
 }
