import STAR_ENUM from "./enums/starEnum";
import RatingPropsModel from "./models/ratingPropsModel";
import "./ratingComponent.css";
import { BsStar, BsStarFill, BsStarHalf } from "react-icons/bs";

function RatingComponent({ title, ratings, isRatingsCountShown, recipeId, onRatingClicked }: RatingPropsModel) {
  const starCount = 5;

  const calculateAverageRating = () => {
    if (!ratings?.length) {
      return 0;
    }

    const totalRating = ratings.reduce((acc, rating) => acc + rating.score, 0);
    return Math.round((totalRating / ratings.length) * 100) / 100;
  };

  const addRating = (event: React.MouseEvent, score: number) => {
    if (!onRatingClicked || !recipeId) {
      return;
    }
    
    event.stopPropagation();
    onRatingClicked(score);
  };

  const getStars = () => {
    const avarageRating = calculateAverageRating();
    const countFullStars = Math.floor(avarageRating);
    const isHalfStarPresent = avarageRating % 1 >= 0.5;
    const countEmptyStars = starCount - countFullStars - Number(isHalfStarPresent);

    const stars = [
      ...Array(countFullStars).fill(STAR_ENUM.FILLED_STAR),
      ...(isHalfStarPresent ? [STAR_ENUM.HALF_STAR] : []),
      ...Array(countEmptyStars).fill(STAR_ENUM.EMPTY_STAR)
    ];

    return stars;
  };

  const renderStar = (star: STAR_ENUM, index: number) => {
    switch (star) {
      case STAR_ENUM.FILLED_STAR:
        return (
          <BsStarFill
            className="star"
            key={index}
            onClick={(event: React.MouseEvent) => addRating(event, index + 1)}
          />
        );
      case STAR_ENUM.HALF_STAR:
        return (
          <BsStarHalf
            className="star"
            key={index}
            onClick={(event: React.MouseEvent) => addRating(event, index + 1)}
          />
        );
      case STAR_ENUM.EMPTY_STAR:
        return (
          <BsStar
            className="star"
            key={index}
            onClick={(event: React.MouseEvent) => addRating(event, index + 1)}
          />
        );
    }
  };

  return (
    <div>
      {title}
      {getStars().map((star: STAR_ENUM, index: number) => renderStar(star, index))}
      {isRatingsCountShown && <div><span>{ratings?.length ?? 0} ratings</span></div>}
    </div>
  );
}

export default RatingComponent;