import { RatingModel } from "../../../models/recipeModel";

export default interface RatingPropsModel {
  title: string;
  ratings: RatingModel[];
  isRatingsCountShown: boolean;
  recipeId?: number;
  onRatingClicked?: (score: number) => void;
}