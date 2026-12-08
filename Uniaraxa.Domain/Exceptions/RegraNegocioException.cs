using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using System.Threading.Tasks;

namespace Uniaraxa.Domain.Exceptions;

public class RegraNegocioException(string mensagem) : Exception(mensagem);