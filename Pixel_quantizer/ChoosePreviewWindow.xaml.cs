using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Pixel_quantizer
{
    public partial class ChoosePreviewWindow : Window
    {
        public ChoosePreviewWindow()
        {
            InitializeComponent();
            TopPanel.setWindow(this);
            TopPanel.setWithCollapseButton(false);
        }
        SelectTextVariant? selected = null;
        string? selectedVariant;

        public void setSelectedVariant(SelectTextVariant variant)
        {
            if (selected != null)
            {
                selected.setChoosed(false);
            }
            selected = variant;
        }

        private void createVariants(List<string> variants)
        {
            foreach (string variant in variants)
            {
                SelectTextVariant stv = new SelectTextVariant();
                stv.setOwner(this);
                stv.setText(variant);
                VariantsListBox.Items.Add(stv);
            }
            if (VariantsListBox.Items.Count > 0)
            {
                SelectTextVariant st = (SelectTextVariant)VariantsListBox.Items[0];
                setSelectedVariant(st);
                st.setChoosed(true);
            }
        }
        public void closed()
        {
            if (selected != null)
            {
                selectedVariant = selected.getText();
                this.DialogResult = true;
                Close();
            }
            else
            {
                selectedVariant = null;
                this.DialogResult = true;
                Close();
            }
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            closed();
        }

        public static string? Show(List<string> variants)
        {
            ChoosePreviewWindow cpw = new ChoosePreviewWindow();
            cpw.createVariants(variants);
            cpw.Owner = Application.Current.MainWindow;
            cpw.ShowDialog();
            return cpw.selectedVariant;
        }
    }
}
