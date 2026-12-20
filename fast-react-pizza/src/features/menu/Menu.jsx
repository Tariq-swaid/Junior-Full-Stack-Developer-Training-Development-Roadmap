import { getMenu } from "../../services/apiRestaurant";
import { useLoaderData } from "react-router-dom";
import Menuitem from "./Menuitem";
function Menu() {
  const menu = useLoaderData();
  console.log(menu);
  return (
    <ul>
      {menu.map((item) => (
        <li key={item.id}>
          <Menuitem pizza={item} />
        </li>
      ))}
    </ul>
  );
}

export async function Loader() {
  const menu = await getMenu();
  return menu;
}

export default Menu;
