using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.Application.UseCases.Posts.Commands.DeletePost;

public record DeletePostCommand(int PostId);
