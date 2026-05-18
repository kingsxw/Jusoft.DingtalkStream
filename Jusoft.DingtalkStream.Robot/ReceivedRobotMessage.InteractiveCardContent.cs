using System.Text.Json;

namespace Jusoft.DingtalkStream.Robot
{
    /// <summary>
    /// 收到互动卡片回调消息的数据结构
    /// </summary>
    public partial class ReceivedRobotMessage
    {
        /// <summary>
        /// 互动卡片回调消息内容
        /// </summary>
        public class InteractiveCardContent
        {
            internal InteractiveCardContent(JsonElement payload)
            {
                this.Payload = payload;
            }

            /// <summary>
            /// 消息的原始 JSON 数据
            /// </summary>
            public JsonElement Payload { get; }

            /// <summary>
            /// 会话ID
            /// </summary>
            public string ConversationId => this.Payload.GetProperty("conversationId").GetString();

            /// <summary>
            /// 会话类型。1：单聊；2：群聊
            /// </summary>
            public string ConversationType => this.Payload.GetProperty("conversationType").GetString();

            /// <summary>
            /// 卡片消息ID
            /// </summary>
            public string CardMessageId => this.Payload.GetProperty("cardMessageId").GetString();

            /// <summary>
            /// 机器人编码
            /// </summary>
            public string RobotCode => this.Payload.GetProperty("robotCode").GetString();

            /// <summary>
            /// 点击卡片按钮的用户的unionId
            /// </summary>
            public string UnionId => this.Payload.TryGetProperty("unionId", out var element) ? element.GetString() : null;

            /// <summary>
            /// 点击卡片按钮的用户的userid
            /// </summary>
            public string UserId => this.Payload.TryGetProperty("userId", out var element) ? element.GetString() : null;

            /// <summary>
            /// 卡片实例ID
            /// </summary>
            public string CardInstanceId => this.Payload.TryGetProperty("cardInstanceId", out var element) ? element.GetString() : null;

            /// <summary>
            /// 卡片模板ID
            /// </summary>
            public string CardTemplateId => this.Payload.TryGetProperty("cardTemplateId", out var element) ? element.GetString() : null;

            /// <summary>
            /// 业务透传的数据
            /// </summary>
            public string OutTrackId => this.Payload.TryGetProperty("outTrackId", out var element) ? element.GetString() : null;

            /// <summary>
            /// 回调按钮的行为类型。0：回调
            /// </summary>
            public string ActionType => this.Payload.TryGetProperty("actionType", out var element) ? element.GetString() : null;

            /// <summary>
            /// 点击的按钮在模板中的唯一标识
            /// </summary>
            public string ActionId => this.Payload.TryGetProperty("actionId", out var element) ? element.GetString() : null;

            /// <summary>
            /// 点击按钮的时间戳，单位毫秒
            /// </summary>
            public long ActionTime => this.Payload.TryGetProperty("actionTime", out var element) ? element.GetInt64() : 0;

            /// <summary>
            /// 当前会话的Webhook地址
            /// </summary>
            public string SessionWebhook => this.Payload.TryGetProperty("sessionWebhook", out var element) ? element.GetString() : null;
        }
    }
}
