using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiForms
{
    public class CommandQueue
    {
        public NetCore Net { get; set; }
        public ApiClientFormLogic Logic { get; set; }
        public List<string> Commands { get; set; } = new List<string>();
        public async Task RunCommandQueue(bool needParseResp = false, Action<string> callback = null, string statusToSet = "CMD_QUEUE")
        {
            if (Net == null)
            {
                throw new InvalidOperationException("NetCore must be set before running the command queue.");
            }
            Logic.Status.Status = statusToSet;
            Logic.Status.CommandResponse = string.Empty;
            foreach (var command in Commands)
            {
                Logic.Status.InnerResponse = string.Empty;
                await Net.SendManualCmd(command);          
                while(string.IsNullOrEmpty(Logic.Status.InnerResponse))
                    await Task.Delay(100);
                if (needParseResp && callback != null)
                    callback(Logic.Status.InnerResponse);
            }
            Logic.Status.Status = "COMMAND";
        }
    }
}
