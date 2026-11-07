using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.IncrementPostView;

public record IncrementPostViewCommand(int PostId);
