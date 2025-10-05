import { useNavigate } from "react-router-dom";


function QuestionItem({id, isClosed, answeredIds, text, start, end}) {

    const navigate = useNavigate();

    function buttonClick(id) {
        if (answeredIds.includes(id)) return;
        if (isClosed) navigate(`/kerdesek/${id}/closedDetails`)
        else navigate(`/kerdesek/${id}/details`);
    }

    let buttonStyle = "w-full mb-5 h-[100px] bg-stone-200 flex flex-col justify-between px-10 py-2 rounded-[20px] "
    answeredIds.includes(id) ? buttonStyle += "bg-zinc-200 text-gray-400" : null;

    return (
        <button className={buttonStyle} onClick={() => buttonClick(id)}>
            <h1 className="font-bold text-[20px]">{text}</h1>
            <div className="flex justify-between">
                <span>Kezdés: <span className="font-bold">{`${start.substr(0, 10)} (${start.slice(11,16)})`}</span></span>
                <span>Lejárat: <span className="font-bold">{`${end.substr(0, 10)} (${end.slice(11,16)})`}</span></span>
            </div>
        </button>
    )
}

export default QuestionItem;