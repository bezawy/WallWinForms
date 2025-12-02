using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wall.Winforms.Data;

namespace Wall.Winforms.ViewModel
{
    public class MainWallViewModel : ViewModelBase
    {
        private readonly IWallDataProvider _dataProvider;

        public MainWallViewModel(IWallDataProvider dataProvider)
        {
            this._dataProvider = dataProvider;
            Walls = new ObservableCollection<WallViewModel>();
        }

        public ObservableCollection<WallViewModel> Walls { get; }


        public void Load()
        {
            var models = _dataProvider.LoadWalls();

            Walls.Clear();

            foreach (var model in models)
            {
                Walls.Add(new WallViewModel(model,_dataProvider));
            }


        }

        public void ExtractPoints() => _dataProvider.ExtractPoints();

        public void WallByFaces()=>_dataProvider.WallFaces();
    }
}
