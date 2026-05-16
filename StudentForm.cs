using System;
using System.Linq;
using System.Windows.Forms;

namespace EtkinlikOtomasyonSistemi
{
    public partial class StudentForm : Form
    {
        EventManager manager;
        string activeStudentName;

        public StudentForm(EventManager eventManager, string studentName)
        {
            InitializeComponent();
            manager = eventManager;
            activeStudentName = studentName;
            this.Text = "Öğrenci Paneli: " + activeStudentName;

            LoadEvents();
            btnKatil.Click += BtnKatil_Click;
        }

        private void LoadEvents()
        {
            dgvKatildigimEtkinlikler.DataSource = null;
            dgvTumEtkinlikler.DataSource = null;

            // Üst tablo: Sadece öğrencinin katıldığı etkinlikler listelenir
            dgvKatildigimEtkinlikler.DataSource = manager.Events.Where(e => e.JoinedUsers.Contains(activeStudentName)).ToList();

            // Alt tablo: Tüm etkinlikler
            dgvTumEtkinlikler.DataSource = manager.Events.ToList();
        }

        private void BtnKatil_Click(object sender, EventArgs e)
        {
            if (dgvTumEtkinlikler.SelectedRows.Count > 0)
            {
                int eventId = (int)dgvTumEtkinlikler.SelectedRows[0].Cells["Id"].Value;

                // EventManager aynı etkinliğe ikinci kez girmeyi zaten engelliyor
                string result = manager.JoinEvent(eventId, activeStudentName);
                MessageBox.Show(result);

                // Başarıyla katıldıysa tablolar anında yenilenir, üst tabloda görünür
                LoadEvents();
            }
            else
            {
                MessageBox.Show("Lütfen tüm etkinlikler listesinden bir etkinlik seçin.");
            }
        }
    }
}