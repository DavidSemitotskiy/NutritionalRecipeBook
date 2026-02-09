import { Document, Page, StyleSheet, Text, View } from "@react-pdf/renderer";
import ShoppingListPdfPropsModel from "./models/shoppingListPdfPropsModel";
import MEASUREMENT_ENUM from "../../core/enums/measurementEnum";

const styles = StyleSheet.create({
  body: {
    paddingTop: 35,
    paddingBottom: 65,
    paddingHorizontal: 35
  },
  title: {
    fontSize: 24,
    textAlign: "center",
    border: 2
  },
  ingredients: {
    border: 2,
    borderTop: 0
  },
  ingredient: {
    flexDirection: "row",
    justifyContent: "space-between",
    marginTop: 10
  }
});

function ShoppingListPdfComponent({ shoppingList }: ShoppingListPdfPropsModel) {
  return (
    <Document>
      <Page style={styles.body}>
        <Text style={styles.title}>Shopping List</Text>
        <View style={styles.ingredients}>
          {shoppingList.shoppingListIngredients.map(ingredient => (
            <View style={styles.ingredient} key={ingredient.id}>
              <Text>{ingredient.ingredientName}</Text>
              <Text>{ingredient.quantity} {MEASUREMENT_ENUM[ingredient.measurement]}</Text>
            </View>
          ))}
        </View>
      </Page>
    </Document>
  );
}

export default ShoppingListPdfComponent;