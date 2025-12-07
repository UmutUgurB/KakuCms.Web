using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Sliders.Dtos
{
    public sealed class SliderOptionsDto
    {
        public bool AutoPlay { get; init; }
        public int AutoPlayIntervalMs { get; init; }
        public bool ShowArrows { get; init; }
        public bool ShowIndicators { get; init; }
    }

    
}
