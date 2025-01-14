using DBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class TaskBaseInfo
    {
        public string reqCode { get; set; }
        public string taskCode { get; set; }
    }
    public class MapInfo
    {
        public string reqCode { get; set; }
        public string mapShortName { get; set; }
        public PositionCodePath[] positionCodePath { get; set; }
        public string robotCount {
            get { return "-1"; }
        }
    }
    public class CreatTaskInfo : TaskBaseInfo
    {
        public string taskTyp { get; set; }
        //  public PositionCodePath[] positionCodePath { get; set; }  
        public string[] userCallCodePath { get; set; }
        public string podCode { get; set; }//货架编号
        public string PositionCodePathToString()
        {
            string Res = null;
            for (int i = 0; i < userCallCodePath.Length; i++)
            {
                Res += userCallCodePath[i]+ ',';
            }
            return Res.Substring(0, Res.Length);
        }
    }
    public class DataFromClient
    {
        public string message { get; set; }
        public TaskBaseInfo taskInfo { set; get; }
        public MapInfo mapInfo { get; set; }
    }
    public class DataFromSever
    {
        public string code { get; set; }
        public string message { get; set; }
        public string reqCode { get; set; }
        public string data { get; set; }
    }
    public class SceneData
    {
        /// <summary>
        /// 用于存放任务的字典，索引为任务码
        /// </summary>
        public Dictionary<string, DBModels. AGVTaskStatus> AGVTasks = new Dictionary<string, DBModels.AGVTaskStatus>();      
        public string SceneCode { get; set; }
        public string ClientIp { get; set; }
        public int TaskTotalCount
        { get {
                var keys = AGVTasks.Keys;
                return keys.Count;
            } }
        public int TaskCompletedCount
        { get {
                var keys = AGVTasks.Keys;
                int count = 0;
                foreach (var item in keys)
                {
                    if (AGVTasks[item].TaskStatus=="9")
                    {
                        count++;
                    }  
                }
                return count;
            } }
        public int TaskRunningCount
        { get {
                var keys = AGVTasks.Keys;
                int count = 0;
                foreach (var item in keys)
                {
                    if (AGVTasks[item].TaskStatus == "2")
                    {
                        count++;
                    }
                }
                return count;
            } }
        public int TaskReadyCount
        { get {
                var keys = AGVTasks.Keys;
                int count = 0;
                foreach (var item in keys)
                {
                    if (AGVTasks[item].TaskStatus == "1")
                    {
                        count++;
                    }
                }
                return count;
            } }
        public int TaskCancelCount
        {
            get
            {
                var keys = AGVTasks.Keys;
                int count = 0;
                foreach (var item in keys)
                {
                    if (AGVTasks[item].TaskStatus == "5")
                    {
                        count++;
                    }
                }
                return count;
            }
        }
    }
    public class AGVStatus
    {
        public string robotCode { set; get; }
        public string robotIp { set; get; }
        public string battery { set; get; }       
        public string status { set; get; }
 
    }   
}
