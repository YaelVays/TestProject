using System.Text.Json;
using TestProject.Entities;

namespace TestProject
{
    public class JsonDataContext
    {
        private readonly string _filePath = "database.json";

        // רשימות נפרדות לכל ישות
        public List<JobCandidate> Candidates { get; set; } = new();
        public List<HomeAssignment> Assignments { get; set; } = new();

        public JsonDataContext() => LoadData();

        public void LoadData()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                var data = JsonSerializer.Deserialize<JsonDataModel>(json);
                if (data != null)
                {
                    Candidates = data.Candidates ?? new();
                    Assignments = data.Assignments ?? new();
                }
            }
        }

        public void SaveChanges()
        {
            var data = new JsonDataModel { Candidates = Candidates, Assignments = Assignments };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }

    // מחלקת עזר פנימית לצורך הסריאליזציה
    public class JsonDataModel
    {
        public List<JobCandidate> Candidates { get; set; }
        public List<HomeAssignment> Assignments { get; set; }
    }
}
