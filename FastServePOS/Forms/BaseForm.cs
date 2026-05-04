using System;
using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;
using FastServePOS.Models;

namespace FastServePOS.Forms
{
    public class BaseForm : Form
    {
        protected BaseForm()
        {
            Font = new Font("Segoe UI", 9F);
            BackColor = UiPalette.Surface;
            StartPosition = FormStartPosition.CenterScreen;
        }

        protected void ShowError(string message)
        {
            MessageBox.Show(message, "FastServe POS", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected void ShowInfo(string message)
        {
            MessageBox.Show(message, "FastServe POS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected bool HasAccess(params UserRole[] roles)
        {
            if (AppSession.Current == null)
            {
                return false;
            }

            foreach (var role in roles)
            {
                if (AppSession.Current.Role == role)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
