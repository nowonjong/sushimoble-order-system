using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;

namespace sushi
{
    public partial class FormPoint : Form
    {
        public FormPoint()
        {
            InitializeComponent();

            Shown += FormPoint_Shown;
        }

        private async void FormPoint_Shown(object sender, EventArgs e)
        {
            try
            {
                var requestData = new
                {
                    Action = "GET_MEMBER",
                    Phone = UserSession.Phone
                };

                string requestJson = JsonSerializer.Serialize(requestData);
                string responseJson = await TcpClient.SendJsonAsync(requestJson);

                using JsonDocument document = JsonDocument.Parse(responseJson);
                JsonElement response = document.RootElement;

                if (response.GetProperty("Status").GetString() == "SUCCESS")
                {
                    int oldPoint = PointStore.TotalPoints;
                    int serverPoint = response.GetProperty("AvailablePoint").GetInt32();
                    int pointChange = serverPoint - oldPoint;

                    if (pointChange != 0)
                    {
                        PointStore.Records.Insert(0, new PointRecord
                        {
                            PointDate = DateTime.Now,
                            Reason = pointChange > 0 ? "주문 적립 또는 포인트 반환" : "서버 포인트 반영", 
                            PointChange = pointChange
                        });
                    }

                    UserSession.Point = serverPoint - PointStore.Records.Sum(record => record.PointChange);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("포인트 조회 실패\n" + ex.Message);
            }

            ShowPointHistory();
        }

        private void ShowPointHistory()
        {
            lbTotalPoint.Text = "총 포인트 : " + PointStore.TotalPoints.ToString("N0") + "P";
            flpPoints.Controls.Clear();

            if (PointStore.Records.Count == 0)
            {
                Label lbEmpty = new Label();
                lbEmpty.Text = "포인트 내역이 없습니다.";
                lbEmpty.AutoSize = true;
                lbEmpty.Margin = new Padding(20);
                flpPoints.Controls.Add(lbEmpty);
                return;
            }

            foreach (PointRecord record in PointStore.Records.OrderByDescending(record => record.PointDate))
            {
                PointHistoryItem item = new PointHistoryItem();
                item.SetPointData(record);
                flpPoints.Controls.Add(item);
            }
        }
    }
}
