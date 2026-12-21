import LinkButton from "../ui/LinkButton";
import Button from "../ui/Button";
import CartItem from "./CartItem";
import { getCart, clearCart, getTotalQuantity } from "./cartSlice";
import { useSelector, useDispatch } from "react-redux";
import { getUser } from "../user/userSlice";

function Cart() {
  const cart = useSelector(getCart);
  const username = useSelector(getUser);
  const totalQuantity = useSelector(getTotalQuantity);
  const dispatch = useDispatch();

  const handleClearCart = () => {
    dispatch(clearCart());
  };

  return (
    <div className="px-4 py-3">
      <LinkButton to="/menu">&larr; Back to menu</LinkButton>

      <h2 className="mt-7 text-xl font-semibold">Your cart, {username}</h2>

      <ul className="mt-3 divide-y divide-stone-200 border-b">
        {cart.map((item) => (
          <CartItem item={item} key={item.pizzaId} />
        ))}
      </ul>

      <div className="mt-6 space-x-2">
        {totalQuantity !== 0 ? (
          <>
            <Button to="/order/new" type="primary">
              Order pizzas
            </Button>

            <Button type="secondary" onClick={handleClearCart}>
              Clear cart
            </Button>
          </>
        ) : (
          <div className="flex flex-col items-center gap-3 p-6 mt-6 text-center border rounded-lg border-stone-200">
            <p className="text-sm text-stone-500">Your cart is empty</p>
            <Button to="/menu" type="primary">
              Order pizzas
            </Button>
          </div>
        )}
      </div>
    </div>
  );
}

export default Cart;
