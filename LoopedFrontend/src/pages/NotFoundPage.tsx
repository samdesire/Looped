import { Link } from "react-router-dom";
import './NotFoundPage.css'

export const NotFoundPage = () => {
    return (
        <>
            <div className="outside_cont">
                <div className="not_found-cont">
                    <h1>404 Not Found</h1>
                    <div className="return_btm">
                        <Link to='/'>Home</Link>
                    </div>
                </div>
            </div>
        </>
    );
}