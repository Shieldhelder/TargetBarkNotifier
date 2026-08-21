using Dalamud.Bindings.ImGui;
using System;

namespace TargetBarkNotifier;

public sealed partial class MainWindow
{
    private void DrawGeneralSettings()
    {
        ImGui.Text("基础设置");

        DrawCheckbox("启用插件", plugin.Configuration.Enabled, value => plugin.Configuration.Enabled = value);

        ImGui.SameLine();
        DrawCheckbox("启用TTS播报", plugin.Configuration.EnableTts, value => plugin.Configuration.EnableTts = value);
        ImGui.TextDisabled("提示：TTS为系统播报，独立于游戏内音量设置；即使游戏静音也会播报。 ");

        var cooldown = plugin.Configuration.RepeatCooldownSeconds;
        ImGui.Text("重复触发冷却(秒)");
        if (ImGui.SliderInt("##repeatCooldown", ref cooldown, 0, 120))
        {
            plugin.Configuration.RepeatCooldownSeconds = cooldown;
            SaveConfig();
        }

        ImGui.Text("推送方式（可同时开启）");
        DrawCheckbox("Bark 推送", plugin.Configuration.EnableBarkPush, value => plugin.Configuration.EnableBarkPush = value);
        ImGui.SameLine();
        DrawCheckbox("NotifyMe 推送", plugin.Configuration.EnableNotifyMePush, value => plugin.Configuration.EnableNotifyMePush = value);
        ImGui.SameLine();
        DrawCheckbox("Server酱3 推送", plugin.Configuration.EnableServerChan3Push, value => plugin.Configuration.EnableServerChan3Push = value);

        var token = plugin.Configuration.BarkToken;
        ImGui.Text("Bark Token");
        ImGui.SetNextItemWidth(560f);
        DrawInputTextWithHint("##barkToken", "Bark Token", ref token, 256, value => plugin.Configuration.BarkToken = value);

        var uuid = plugin.Configuration.NotifyMeUuid;
        ImGui.Text("NotifyMe UUID");
        ImGui.SetNextItemWidth(560f);
        DrawInputTextWithHint("##notifyMeUuid", "NotifyMe UUID", ref uuid, 256, value => plugin.Configuration.NotifyMeUuid = value);

        var serverChan3Key = plugin.Configuration.ServerChan3Key;
        ImGui.Text("Server酱3 SendKey");
        ImGui.SetNextItemWidth(560f);
        DrawInputTextWithHint("##serverChan3Key", "Server酱3 SendKey (以sctp开头)", ref serverChan3Key, 256, value => plugin.Configuration.ServerChan3Key = value);

        DrawCheckbox("Server酱3 使用代理", plugin.Configuration.EnableServerChan3Proxy, value => plugin.Configuration.EnableServerChan3Proxy = value);
        if (plugin.Configuration.EnableServerChan3Proxy)
        {
            var proxyScheme = plugin.Configuration.ServerChan3ProxyScheme switch
            {
                "https" => 1,
                "socks5" => 2,
                _ => 0
            };
            ImGui.Text("代理协议");
            ImGui.SetNextItemWidth(180f);
            if (ImGui.Combo("##serverChan3ProxyScheme", ref proxyScheme, "HTTP\0HTTPS\0SOCKS5\0"))
            {
                plugin.Configuration.ServerChan3ProxyScheme = proxyScheme switch
                {
                    1 => "https",
                    2 => "socks5",
                    _ => "http"
                };
                SaveConfig();
            }

            var proxyHost = plugin.Configuration.ServerChan3ProxyHost;
            ImGui.Text("代理地址");
            ImGui.SetNextItemWidth(360f);
            DrawInputTextWithHint("##serverChan3ProxyHost", "例如: 123.45.67.89（不要填写 http://）", ref proxyHost, 256, value => plugin.Configuration.ServerChan3ProxyHost = value);

            var proxyPort = plugin.Configuration.ServerChan3ProxyPort;
            ImGui.Text("代理端口");
            ImGui.SetNextItemWidth(180f);
            if (ImGui.InputInt("##serverChan3ProxyPort", ref proxyPort))
            {
                plugin.Configuration.ServerChan3ProxyPort = proxyPort;
                SaveConfig();
            }

            var proxyUsername = plugin.Configuration.ServerChan3ProxyUsername;
            ImGui.Text("代理用户名（可选）");
            ImGui.SetNextItemWidth(360f);
            DrawInputTextWithHint("##serverChan3ProxyUsername", "无用户名时留空", ref proxyUsername, 256, value => plugin.Configuration.ServerChan3ProxyUsername = value);

            var proxyPassword = plugin.Configuration.ServerChan3ProxyPassword;
            ImGui.Text("代理密码（可选）");
            ImGui.SetNextItemWidth(360f);
            if (ImGui.InputTextWithHint("##serverChan3ProxyPassword", "无密码时留空", ref proxyPassword, 256, ImGuiInputTextFlags.Password))
            {
                plugin.Configuration.ServerChan3ProxyPassword = proxyPassword;
                SaveConfig();
            }
            ImGui.TextDisabled("代理仅用于 Server酱3；Bark 和 NotifyMe 保持直连。修改后从下一次推送生效。");
        }

        ImGui.Separator();
        ImGui.Text("推送前缀设置");

        var prefix = plugin.Configuration.PushPrefix;
        ImGui.Text("前缀内容");
        ImGui.SetNextItemWidth(400f);
        DrawInputTextWithHint("##pushPrefix", "例如: [1号机]", ref prefix, 64, value => plugin.Configuration.PushPrefix = value);
        ImGui.TextDisabled("支持占位符: {name}, {server}(归属服务器), {currentserver}(当前服务器)");

        var prefixLocation = plugin.Configuration.PushPrefixLocation;
        ImGui.Text("前缀位置");
        ImGui.SetNextItemWidth(400f);
        ImGui.Combo("##prefixLocation", ref prefixLocation, "不添加\0标题\0内容\0标题和内容\0");
        if (ImGui.IsItemEdited())
        {
            plugin.Configuration.PushPrefixLocation = prefixLocation;
            SaveConfig();
        }

        if (ImGui.Button("发送测试推送"))
        {
            plugin.TriggerTestPush();
        }

    }
}
