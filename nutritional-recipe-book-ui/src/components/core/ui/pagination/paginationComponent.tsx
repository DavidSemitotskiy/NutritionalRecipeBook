import PaginationPropsModel from "./models/paginationPropsModel";
import "./paginationComponent.css";

function PaginationComponent({
  currentPage,
  changePage,
  totalElementsCount,
  pageSize,
}: PaginationPropsModel) {
  const totalPagesCount = Math.ceil(totalElementsCount / pageSize);

  if (totalPagesCount === 1) {
    return null;
  }

  return (
    <div className="pagination-container">
      {Array.from({ length: totalPagesCount }, (_, index) => (
        <button
          key={index + 1}
          onClick={() => changePage(index + 1)}
          className={currentPage === index + 1 ? "active" : ""}
        >
          {index + 1}
        </button>
      ))}
    </div>
  );
}

export default PaginationComponent;