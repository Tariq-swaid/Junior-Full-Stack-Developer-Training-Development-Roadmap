import { Link } from "react-router-dom";
import SearchOrder from "../order/SearchOrder";

function Header() {
  return (
    <header>
      <Link to="/">Home</Link>
      <SearchOrder />
    </header>
  );
}

export default Header;
