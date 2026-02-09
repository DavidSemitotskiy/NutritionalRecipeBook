import "./modalComponent.css";
import ModalPropsModel from "./models/modalPropsModel";

function ModalComponent({ isOpen, onClose, onConfirm, title, message }: ModalPropsModel) {
  if (!isOpen) {
    return null;
  }

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <h2>{title}</h2>
        <p>{message}</p>
        <button className="button yes-button" onClick={onConfirm}>Yes</button>
        <button className="button no-button" onClick={onClose}>No</button>
      </div>
    </div>
  );
}

export default ModalComponent;