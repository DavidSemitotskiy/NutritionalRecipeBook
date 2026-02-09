import toast from "react-hot-toast";
import { AiFillWarning } from "react-icons/ai";

function warning(message: string) {
  toast(() => (
    <span>
      <AiFillWarning /> {message}
    </span>
  ));
}

export {warning};