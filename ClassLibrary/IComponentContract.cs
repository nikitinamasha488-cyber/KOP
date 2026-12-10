using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentOrientedPlatform;

public interface IComponentContract
{
    string Id { get; }
    string Title { get; }
    string Category { get; }
    UserControl Control { get; }
}
